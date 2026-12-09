using System.Collections.Generic;

namespace Zeke.Localization
{
    public interface ITokenProvider
    {
        public void PopulateTokens(Dictionary<string, object> tokens);
    }
}