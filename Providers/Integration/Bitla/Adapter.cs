using Providers.Common;
using Providers.Interfaces;

namespace Providers.Integration.Bitla
{
    [Provider(71)]
    public class Adapter : ISeatLayout, IFareDetails
    {
        public async Task<string> GetFareDetailsAsync()
        {
            return "Fare details for Bitla provider";
        }

        public async Task<string> GetSeatLayoutAsync()
        {
            return "Seat layout for Bitla provider";
        }
    }
}
