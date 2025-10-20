using Microsoft.EntityFrameworkCore;
using PurchaseApi.Data;
using PurchaseApi.Models;

namespace PurchaseApi.Services;

public class PurchaseService : IPurchaseService
{
    private readonly AppDbContext _db;
    private readonly ITreasuryClient _treasuryClient;

    public PurchaseService(AppDbContext db, ITreasuryClient treasuryClient)
    {
        _db = db;
        _treasuryClient = treasuryClient;
    }

    public async Task<Purchase> CreateAsync(string description, DateOnly transactionDate, decimal amountUsd)
    {
        var p = new Purchase
        {
            Id = Guid.NewGuid(),
            Description = description,
            TransactionDate = transactionDate,
            AmountUsd = decimal.Round(amountUsd, 2, MidpointRounding.AwayFromZero),
            CreatedAt = DateTime.UtcNow
        };

        _db.Purchases.Add(p);
        await _db.SaveChangesAsync();
        return p;
    }

    public Task<Purchase?> GetAsync(Guid id)
    {
        return _db.Purchases.FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<ConvertedPurchaseResult> ConvertAsync(Guid id, string targetCurrency)
    {
        var purchase = await GetAsync(id);
        if (purchase is null) throw new KeyNotFoundException("Purchase not found");

        // Try find rate in DB cache
        var rate = await _db.ExchangeRates
            .Where(r => r.Currency == targetCurrency && r.RateDate <= purchase.TransactionDate)
            .OrderByDescending(r => r.RateDate)
            .FirstOrDefaultAsync();

        if (rate == null)
        {
            // Fetch from Treasury client for currency and date window
            var earliest = purchase.TransactionDate.AddMonths(-6);
            var fetched = await _treasuryClient.GetRatesUpToDateAsync(targetCurrency, purchase.TransactionDate, earliest);
            if (fetched == null || !fetched.Any())
            {
                throw new InvalidOperationException($"No exchange rate available for {targetCurrency} on or before {purchase.TransactionDate} within 6 months.");
            }

            // pick the closest (max date)
            var chosen = fetched.OrderByDescending(f => f.RateDate).First();

            // cache
            var er = new ExchangeRate
            {
                Currency = chosen.Currency,
                RateDate = chosen.RateDate,
                Rate = chosen.Rate,
                Source = chosen.Source
            };
            _db.ExchangeRates.Add(er);
            await _db.SaveChangesAsync();
            rate = er;
        }

        // validate within 6 months
        if (rate.RateDate < purchase.TransactionDate.AddMonths(-6))
        {
            throw new InvalidOperationException($"No exchange rate available for {targetCurrency} on or before {purchase.TransactionDate} within 6 months.");
        }

        var converted = decimal.Round(purchase.AmountUsd * rate.Rate, 2, MidpointRounding.AwayFromZero);

        return new ConvertedPurchaseResult
        {
            Id = purchase.Id,
            Description = purchase.Description,
            TransactionDate = purchase.TransactionDate,
            AmountUsd = purchase.AmountUsd,
            TargetCurrency = rate.Currency,
            ExchangeRateDate = rate.RateDate,
            ExchangeRate = rate.Rate,
            AmountTargetCurrency = converted
        };
    }
}
