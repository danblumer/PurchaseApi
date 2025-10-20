using PurchaseApi.Models;

namespace PurchaseApi.Services;

public interface IPurchaseService
{
    Task<Purchase> CreateAsync(string description, DateOnly transactionDate, decimal amountUsd);
    Task<Purchase?> GetAsync(Guid id);
    Task<ConvertedPurchaseResult> ConvertAsync(Guid id, string targetCurrency);
}
