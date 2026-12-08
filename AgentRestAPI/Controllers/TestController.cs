using AgentRestAPI.Controllers.BaseControllers;
using Microsoft.AspNetCore.Mvc;
using Providers.Interfaces;

namespace AgentRestAPI.Controllers
{
    public class TestController : AgentControllerBase
    {
        private readonly IProviderFactory providerFactory;
        public TestController(IProviderFactory providerFactory)
        {
            this.providerFactory = providerFactory;
        }

        [HttpGet("seat")]
        public async Task<object> seat(int providerId)
        {
            var provSeatLayout = providerFactory.GetProvider<ISeatLayout>(providerId);
            return provSeatLayout != null ? await provSeatLayout.GetSeatLayoutAsync() : string.Empty;
        }

        [HttpGet("fare")]
        public async Task<object> fare(int providerId)
        {
            var provFareDetails = providerFactory.GetProvider<IFareDetails>(providerId);
            return provFareDetails != null ? await provFareDetails.GetFareDetailsAsync() : string.Empty;
        }
    }
}
