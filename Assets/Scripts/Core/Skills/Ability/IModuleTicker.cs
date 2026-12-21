namespace Zeke.Abilities
{
    public interface IModuleTicker
    {
        void RegisterInactiveTickable(IInactiveTickableModule tickable);
        void RegisterActiveTickable(IActiveTickableModule tickable);
        void RegisterLateTickable(ILateTickableModule tickable);
    }
}