using Providers.Common;
using Providers.Interfaces;


namespace Providers.Integration.Abhibus4
{
    [Provider(115)]
    public class Adapter : ISeatLayout
    {
        public async Task<string> GetSeatLayoutAsync()
        {
            return "Seat layout for Abhibus4 provider";
        }
    }
}
