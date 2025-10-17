using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RLI.AspNetCore.Testing;

namespace RLI.Enterprise.DPF_Lookup.IntegrationTests
{
    [TestClass]
    public class AssemblyInitialize
    {
        public static IHost Host => TestServerFactory.Host;
        internal static RliWebApplicationFactory<Program> TestServerFactory { get; private set; }

        private static IServiceProvider _services;
        public static T Get<T>() => _services.GetRequiredService<T>();

        [AssemblyInitialize]
        public static void AssemblyInit(TestContext _)
        {
            EnvironmentVariablesFixture.ApplyEnvironmentVariables();

            TestServerFactory = new RliWebApplicationFactory<Program>();
            TestServerFactory.ConfigureAdditionalServices(services =>
            {
                // Add any test specific DI items/overrides here
            });

            _services = TestServerFactory.Services.CreateScope().ServiceProvider;
        }

        [AssemblyCleanup]
        public static async Task CleanupAsync()
        {
            await TestServerFactory.DisposeAsync();
        }
    }
}
