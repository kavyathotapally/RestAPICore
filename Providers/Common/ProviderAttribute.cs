namespace Providers.Common
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class ProviderAttribute : Attribute
    {
        public int ProviderId { get; }

        public ProviderAttribute(int providerId)
        {
            ProviderId = providerId;
        }
    }
}
