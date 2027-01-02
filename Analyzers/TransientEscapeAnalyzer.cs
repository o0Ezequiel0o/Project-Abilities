using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TransientEscapeAnalyzer : DiagnosticAnalyzer
{
    public const string DiagnosticId = "POOL001";

    private const string TransientAttributeMetadataName = "TransientOnlyAttribute";
    private const string AllowTransientAttributeMetadataName = "AllowTransientAttribute";

    private static readonly DiagnosticDescriptor Rule = new DiagnosticDescriptor(
        id: DiagnosticId,
        title: "Do not store pooled interface beyond local scope",
        messageFormat: "'{0}' is marked [TransientOnly] and cannot be stored in a field, property, collection or closure",
        category: "Usage",
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();

        context.RegisterCompilationStartAction(compilationContext =>
        {
            var compilation = compilationContext.Compilation;
            var transientAttr = compilation.GetTypeByMetadataName(TransientAttributeMetadataName);
            if (transientAttr is null)
                return;

            var allowTransientAttr = compilation.GetTypeByMetadataName(AllowTransientAttributeMetadataName);

            compilationContext.RegisterSymbolAction(
                ctx => AnalyzeMember(ctx, transientAttr, allowTransientAttr),
                SymbolKind.Field,
                SymbolKind.Property);

            compilationContext.RegisterOperationAction(
                ctx => AnalyzeAssignment(ctx, transientAttr, allowTransientAttr),
                OperationKind.SimpleAssignment);

            compilationContext.RegisterOperationAction(
                ctx => AnalyzeLambda(ctx, transientAttr, allowTransientAttr),
                OperationKind.AnonymousFunction);
        });
    }

    private static void AnalyzeMember(SymbolAnalysisContext ctx, INamedTypeSymbol transientAttr, INamedTypeSymbol? allowTransientAttr)
    {
        var member = ctx.Symbol;

        if (HasAttribute(member, allowTransientAttr)) return;

        var memberType = member switch
        {
            IFieldSymbol field => field.Type,
            IPropertySymbol prop => prop.Type,
            _ => null
        };

        if (memberType is not INamedTypeSymbol namedType || !namedType.IsGenericType) return;

        var typeParams = namedType.OriginalDefinition.TypeParameters;
        var typeArgs = namedType.TypeArguments;

        for (int i = 0; i < typeArgs.Length; i++)
        {
            if (!IsTransientInterface(typeArgs[i], transientAttr)) continue;
            if (HasAttribute(typeParams[i], allowTransientAttr)) continue;

            ctx.ReportDiagnostic(Diagnostic.Create(Rule, member.Locations[0], typeArgs[i].Name));
        }
    }

    private static void AnalyzeAssignment(OperationAnalysisContext ctx, INamedTypeSymbol transientAttr, INamedTypeSymbol? allowTransientAttr)
    {
        var assign = (ISimpleAssignmentOperation)ctx.Operation;

        if (!IsTransientInterface(assign.Value.Type, transientAttr)) return;
        if (HasAttribute(ctx.ContainingSymbol, allowTransientAttr)) return;
        if (assign.Target is ILocalReferenceOperation || assign.Target is IParameterReferenceOperation) return;

        if (assign.Target is IMemberReferenceOperation memberRef && HasAttribute(memberRef.Member, allowTransientAttr)) return;

        if (assign.Target is IMemberReferenceOperation || assign.Target is IArrayElementReferenceOperation || assign.Target.Kind == OperationKind.PropertyReference)
        {
            ctx.ReportDiagnostic(Diagnostic.Create(Rule, assign.Syntax.GetLocation(), assign.Value.Type!.Name));
        }
    }

    private static void AnalyzeLambda(OperationAnalysisContext ctx, INamedTypeSymbol transientAttr, INamedTypeSymbol? allowTransientAttr)
    {
        if (HasAttribute(ctx.ContainingSymbol, allowTransientAttr)) return;

        var lambda = (IAnonymousFunctionOperation)ctx.Operation;
        var semanticModel = lambda.SemanticModel;

        if (semanticModel is null) return;

        var dataFlow = semanticModel.AnalyzeDataFlow(lambda.Syntax);

        if (dataFlow is null || !dataFlow.Succeeded) return;

        foreach (var symbol in dataFlow.CapturedInside)
        {
            var type = symbol switch
            {
                ILocalSymbol local => local.Type,
                IParameterSymbol param => param.Type,
                _ => null
            };

            if (IsTransientInterface(type, transientAttr))
            {
                ctx.ReportDiagnostic(Diagnostic.Create(Rule, lambda.Syntax.GetLocation(), type!.Name));
            }
        }
    }

    private static bool IsTransientInterface(ITypeSymbol? type, INamedTypeSymbol transientAttr)
    {
        if (type is null || type.TypeKind != TypeKind.Interface) return false;
        return HasAttribute(type, transientAttr) || type.AllInterfaces.Any(i => HasAttribute(i, transientAttr));
    }

    private static bool HasAttribute(ISymbol symbol, INamedTypeSymbol? attrType)
    {
        if (attrType is null) return false;
        return symbol.GetAttributes().Any(a => SymbolEqualityComparer.Default.Equals(a.AttributeClass, attrType));
    }
}