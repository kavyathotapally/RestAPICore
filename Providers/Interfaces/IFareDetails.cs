using System;
using System.Collections.Generic;
using System.Text;

namespace Providers.Interfaces
{
    public interface IFareDetails
    {
        Task<string> GetFareDetailsAsync();
    }
}
