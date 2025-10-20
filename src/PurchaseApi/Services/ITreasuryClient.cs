using PurchaseApi.Models;

namespace PurchaseApi.Services;

public interface ITreasuryClient
{
    Task<List<ExchangeRate>> GetRatesUpToDateAsync(string currencyCode, DateOnly upToDate, DateOnly earliestDate);
}
