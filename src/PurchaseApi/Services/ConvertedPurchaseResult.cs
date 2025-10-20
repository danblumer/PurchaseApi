namespace PurchaseApi.Services;

public class ConvertedPurchaseResult
{
    public Guid Id { get; set; }
    public string Description { get; set; } = null!;
    public DateOnly TransactionDate { get; set; }
    public decimal AmountUsd { get; set; }
    public string TargetCurrency { get; set; } = null!;
    public DateOnly ExchangeRateDate { get; set; }
    public decimal ExchangeRate { get; set; }
    public decimal AmountTargetCurrency { get; set; }
}
