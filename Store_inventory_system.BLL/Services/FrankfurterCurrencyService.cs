using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace Store_inventory_system.BLL.Services
{
    public sealed class ExchangeRateResult
    {
        [JsonPropertyName("date")]
        public string Date { get; set; } = string.Empty;

        [JsonPropertyName("base")]
        public string Base { get; set; } = string.Empty;

        [JsonPropertyName("quote")]
        public string Quote { get; set; } = string.Empty;

        [JsonPropertyName("rate")]
        public decimal Rate { get; set; }
    }

    public interface ICurrencyService
    {
        Task<ExchangeRateResult> GetRateAsync(string baseCurrency, string quoteCurrency, CancellationToken ct = default);
        Task<decimal> ConvertAsync(decimal amount, string fromCurrency, string toCurrency, CancellationToken ct = default);
    }

    public sealed class FrankfurterCurrencyService : ICurrencyService
    {
        private static readonly HttpClient _http = new()
        {
            BaseAddress = new Uri("https://api.frankfurter.dev/"),
            Timeout = TimeSpan.FromSeconds(10)
        };

        // Simple in-memory cache so we don't spam the public endpoint
        private readonly Dictionary<string, (ExchangeRateResult Result, DateTime FetchedAt)> _cache = new(StringComparer.OrdinalIgnoreCase);
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(30);

        public async Task<ExchangeRateResult> GetRateAsync(string baseCurrency, string quoteCurrency, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(baseCurrency))
                throw new ArgumentException("Base currency is required.", nameof(baseCurrency));
            if (string.IsNullOrWhiteSpace(quoteCurrency))
                throw new ArgumentException("Quote currency is required.", nameof(quoteCurrency));

            string baseCode = baseCurrency.Trim().ToUpperInvariant();
            string quoteCode = quoteCurrency.Trim().ToUpperInvariant();

            if (baseCode == quoteCode)
            {
                return new ExchangeRateResult
                {
                    Date = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                    Base = baseCode,
                    Quote = quoteCode,
                    Rate = 1m
                };
            }

            string cacheKey = $"{baseCode}_{quoteCode}";
            if (_cache.TryGetValue(cacheKey, out var cached) && DateTime.UtcNow - cached.FetchedAt < CacheDuration)
                return cached.Result;

            // Frankfurter v2 single-pair endpoint: /v2/rate/{base}/{quote}
            string url = $"v2/rate/{baseCode.ToLowerInvariant()}/{quoteCode.ToLowerInvariant()}";
            var result = await _http.GetFromJsonAsync<ExchangeRateResult>(url, ct)
                ?? throw new InvalidOperationException($"Empty response from Frankfurter for {baseCode}/{quoteCode}.");

            _cache[cacheKey] = (result, DateTime.UtcNow);
            return result;
        }

        public async Task<decimal> ConvertAsync(decimal amount, string fromCurrency, string toCurrency, CancellationToken ct = default)
        {
            var rate = await GetRateAsync(fromCurrency, toCurrency, ct);
            return Math.Round(amount * rate.Rate, 2);
        }
    }
}
