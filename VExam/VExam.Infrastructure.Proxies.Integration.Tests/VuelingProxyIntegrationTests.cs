using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;
using VExam.Infrastructure.Proxies.Implementations;
using VExam.Infrastructure.Proxies.Dtos;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using Serilog;
using Serilog.Extensions.Logging;

namespace VExam.Infrastructure.Proxies.Integration.Tests
{
    [TestClass]
    public sealed class VuelingProxyIntegrationTests
    {
        private VuelingProxy _proxy = null!;

        [TestInitialize]
        public void Setup()
        {
            var httpClientFactory = new HttpClientFactoryForIntegration();

            // Configure Serilog for test logging
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console()
                .CreateLogger();

            var serilogLogger = new SerilogLoggerFactory(Log.Logger).CreateLogger<VuelingProxy>();
            _proxy = new VuelingProxy(httpClientFactory, serilogLogger);
        }

        [TestMethod]
        public async Task GetFlightsAsync_Returns_ValidData()
        {
            var result = await _proxy.GetFlightsAsync(CancellationToken.None);

            Assert.IsNotNull(result.Result, "Result should not be null");
            Assert.IsFalse(result.HasErrors, "Operation should be successful");
            Assert.IsTrue(result.Result?.Any() == true, "Result list should not be empty");
        }

        [TestMethod]
        public async Task GetPassengersAsync_Returns_ValidData()
        {
            var result = await _proxy.GetPassengersAsync(CancellationToken.None);

            Assert.IsNotNull(result.Result, "Result should not be null");
            Assert.IsFalse(result.HasErrors, "Operation should be successful");
            Assert.IsTrue(result.Result?.Any() == true, "Result list should not be empty");
        }

        [TestMethod]
        public async Task GetBaggagesAsync_Returns_ValidData()
        {
            var result = await _proxy.GetBaggagesAsync(CancellationToken.None);

            Assert.IsNotNull(result.Result, "Result should not be null");
            Assert.IsFalse(result.HasErrors, "Operation should be successful");
            Assert.IsTrue(result.Result?.Any() == true, "Result list should not be empty");
        }

        // Simple IHttpClientFactory implementation for integration tests
        private sealed class HttpClientFactoryForIntegration : IHttpClientFactory
        {
            public HttpClient CreateClient(string name)
            {
                return new HttpClient
                {
                    BaseAddress = new Uri("https://otd-exams-data.vueling.app/vueling-skywalker/")
                };
            }
        }
    }
}