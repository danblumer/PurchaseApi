using System.Globalization;
using System.Text.Json;
using PurchaseApi.Models;

namespace PurchaseApi.Services;

public class TreasuryClient : ITreasuryClient
{
    private readonly HttpClient _http;
    private readonly Dictionary<string, string> _currencyMap = new()
    {
        {"BRL", "Brazil-Real"},
        {"EUR", "Euro-Area-Euro"},
        {"GBP", "UnitedKingdom-Pound"},
        {"JPY", "Japan-Yen"},
        {"CAD", "Canada-Dollar"},
        {"MXN", "Mexico-Peso"},
        {"CHF", "Switzerland-Franc"},
        {"AUD", "Australia-Dollar"}
    };

    public TreasuryClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<ExchangeRate>> GetRatesUpToDateAsync(string currencyCode, DateOnly upToDate, DateOnly earliestDate)
    {
        if (!_currencyMap.TryGetValue(currencyCode.ToUpper(), out var currencyDesc))
            throw new ArgumentException($"Unsupported currency code: {currencyCode}");

        var apiUrl =
            $"https://api.fiscaldata.treasury.gov/services/api/fiscal_service/v1/accounting/od/rates_of_exchange" +
            $"?fields=country_currency_desc,exchange_rate,record_date" +
            $"&filter=country_currency_desc:in:({currencyDesc}),record_date:lte:{upToDate:yyyy-MM-dd}" +
            $"&sort=-record_date&page[size]=10";

        var response = await _http.GetAsync(apiUrl);
        if (!response.IsSuccessStatusCode)
            throw new Exception($"Error fetching data from Treasury API: {response.StatusCode}");

        var json = await response.Content.ReadAsStringAsync();

        using var doc = JsonDocument.Parse(json);
        var list = new List<ExchangeRate>();

        if (!doc.RootElement.TryGetProperty("data", out var dataEl)) return list;

        foreach (var el in dataEl.EnumerateArray())
        {
            var dateStr = el.GetProperty("record_date").GetString();
            var rateStr = el.GetProperty("exchange_rate").GetString();
            if (DateOnly.TryParse(dateStr, out var rateDate) && rateDate >= earliestDate)
            {
                list.Add(new ExchangeRate
                {
                    Currency = currencyCode.ToUpper(),
                    RateDate = rateDate,
                    Rate = decimal.Parse(rateStr!, CultureInfo.InvariantCulture),
                    Source = "TreasuryAPI"
                });
            }
        }

        return list;
    }
}
