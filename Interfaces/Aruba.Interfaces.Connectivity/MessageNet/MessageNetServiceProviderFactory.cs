using System.Configuration;

namespace Aruba.Interfaces.Connectivity.MessageNet
{
    public static class MessageNetServiceProviderFactory
    {
        private static readonly bool IsMockEnabled = ConfigurationManager.AppSettings["Fiber.Voice.MessageNetMocked"].ToBool(false);

        public static IMessageNetServiceProvider GetProvider() => IsMockEnabled ? GetProviderMock() : GetProviderReal();

        public static IMessageNetServiceProvider GetProviderReal() => new MessageNetServiceProvider();

        public static IMessageNetServiceProvider GetProviderMock() => new MessageNetServiceProviderMock();
    }
}
