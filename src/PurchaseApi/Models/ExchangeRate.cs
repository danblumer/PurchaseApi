namespace PurchaseApi.Models;

public class ExchangeRate
{
    public int Id { get; set; }
    public string Currency { get; set; } = null!; // ISO 3
    public DateOnly RateDate { get; set; }
    public decimal Rate { get; set; } // 1 USD = Rate * targetCurrency
    public string? Source { get; set; }
}
