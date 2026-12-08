namespace Providers.Interfaces
{
    public interface IProviderFactory
    {
        TProvider? GetProvider<TProvider>(int providerId)
        where TProvider : class;
    }
}
