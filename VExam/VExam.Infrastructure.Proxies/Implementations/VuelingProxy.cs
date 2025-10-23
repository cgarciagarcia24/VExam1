using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Text.Json.Serialization;
using VExam.Infrastructure.Proxies.Contracts;
using VExam.Infrastructure.Proxies.Dtos;
using VExam.XCutting;

namespace VExam.Infrastructure.Proxies.Implementations
{
    public class VuelingProxy(IHttpClientFactory httpClientFactory, ILogger<VuelingProxy> logger) : IVuelingProxy
    {
        private readonly ILogger<VuelingProxy> _logger = logger;
        private readonly HttpClient _httpClient = httpClientFactory.CreateClient("VuelingProxy");

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            ReferenceHandler = ReferenceHandler.IgnoreCycles,
            PropertyNameCaseInsensitive = true,
            MaxDepth = 10,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public async Task<OperationResult<IEnumerable<VuelingFlightDto>>> GetFlightsAsync(CancellationToken cancellationToken)
        {
            var operationResult = new OperationResult<IEnumerable<VuelingFlightDto>>();

            try
            {
                _logger.LogInformation("Calling Vueling API to get the list...");

                using var response = await _httpClient.GetAsync("flights.json", cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Vueling API returned HTTP {StatusCode}", response.StatusCode);
                    return operationResult
                        .AddError((int)response.StatusCode, $"Vueling API returned error: {response.StatusCode}");
                }

                var json = await response.Content.ReadAsStringAsync(cancellationToken);

                try
                {
                    var list = JsonSerializer.Deserialize<IEnumerable<VuelingFlightDto>>(json, _jsonOptions);

                    if (list is null)
                    {
                        _logger.LogWarning("Deserialized list was null");
                        return operationResult
                            .AddError(1001, "Deserialized list was null")
                            .AddResult([]);
                    }

                    _logger.LogInformation("Successfully deserialized {Count} Vueling entries", list.Count());
                    return operationResult.AddResult(list);
                }
                catch (JsonException jsonEx)
                {
                    _logger.LogError(jsonEx, "Error deserializing JSON from Vueling API");
                    return operationResult
                        .AddError(1002, "Error deserializing JSON response.")
                        .AddException(jsonEx);
                }
            }
            catch (TaskCanceledException tcex)
            {
                _logger.LogWarning(tcex, "Vueling API request was canceled");
                return operationResult
                    .AddError(1004, "Vueling API request was canceled.")
                    .AddException(tcex);
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "Network error calling Vueling API");
                return operationResult
                    .AddError(1003, "Network error calling Vueling API.")
                    .AddException(httpEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in ForbesProxy");
                return operationResult
                    .AddError(9999, "Unexpected error in ForbesProxy.")
                    .AddException(ex);
            }
        }

        public async Task<OperationResult<IEnumerable<VuelingPassengerDto>>> GetPassengersAsync(CancellationToken cancellationToken)
        {
            var operationResult = new OperationResult<IEnumerable<VuelingPassengerDto>>();

            try
            {
                _logger.LogInformation("Calling Vueling API to get the list...");

                using var response = await _httpClient.GetAsync("passengers.json", cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Vueling API returned HTTP {StatusCode}", response.StatusCode);
                    return operationResult
                        .AddError((int)response.StatusCode, $"Vueling API returned error: {response.StatusCode}");
                }

                var json = await response.Content.ReadAsStringAsync(cancellationToken);

                try
                {
                    var list = JsonSerializer.Deserialize<IEnumerable<VuelingPassengerDto>>(json, _jsonOptions);

                    if (list is null)
                    {
                        _logger.LogWarning("Deserialized list was null");
                        return operationResult
                            .AddError(1001, "Deserialized list was null")
                            .AddResult([]);
                    }

                    _logger.LogInformation("Successfully deserialized {Count} Vueling entries", list.Count());
                    return operationResult.AddResult(list);
                }
                catch (JsonException jsonEx)
                {
                    _logger.LogError(jsonEx, "Error deserializing JSON from Vueling API");
                    return operationResult
                        .AddError(1002, "Error deserializing JSON response.")
                        .AddException(jsonEx);
                }
            }
            catch (TaskCanceledException tcex)
            {
                _logger.LogWarning(tcex, "Vueling API request was canceled");
                return operationResult
                    .AddError(1004, "Vueling API request was canceled.")
                    .AddException(tcex);
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "Network error calling Vueling API");
                return operationResult
                    .AddError(1003, "Network error calling Vueling API.")
                    .AddException(httpEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in ForbesProxy");
                return operationResult
                    .AddError(9999, "Unexpected error in ForbesProxy.")
                    .AddException(ex);
            }
        }

        public async Task<OperationResult<IEnumerable<VuelingBaggageDto>>> GetBaggagesAsync(CancellationToken cancellationToken)
        {
            var operationResult = new OperationResult<IEnumerable<VuelingBaggageDto>>();

            try
            {
                _logger.LogInformation("Calling Vueling API to get the list...");

                using var response = await _httpClient.GetAsync("baggage.json", cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Vueling API returned HTTP {StatusCode}", response.StatusCode);
                    return operationResult
                        .AddError((int)response.StatusCode, $"Vueling API returned error: {response.StatusCode}");
                }

                var json = await response.Content.ReadAsStringAsync(cancellationToken);

                try
                {
                    var list = JsonSerializer.Deserialize<IEnumerable<VuelingBaggageDto>>(json, _jsonOptions);

                    if (list is null)
                    {
                        _logger.LogWarning("Deserialized list was null");
                        return operationResult
                            .AddError(1001, "Deserialized list was null")
                            .AddResult([]);
                    }

                    _logger.LogInformation("Successfully deserialized {Count} Vueling entries", list.Count());
                    return operationResult.AddResult(list);
                }
                catch (JsonException jsonEx)
                {
                    _logger.LogError(jsonEx, "Error deserializing JSON from Vueling API");
                    return operationResult
                        .AddError(1002, "Error deserializing JSON response.")
                        .AddException(jsonEx);
                }
            }
            catch (TaskCanceledException tcex)
            {
                _logger.LogWarning(tcex, "Vueling API request was canceled");
                return operationResult
                    .AddError(1004, "Vueling API request was canceled.")
                    .AddException(tcex);
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "Network error calling Vueling API");
                return operationResult
                    .AddError(1003, "Network error calling Vueling API.")
                    .AddException(httpEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in ForbesProxy");
                return operationResult
                    .AddError(9999, "Unexpected error in ForbesProxy.")
                    .AddException(ex);
            }
        }
    }
}
