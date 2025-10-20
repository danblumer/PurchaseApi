using System.ComponentModel.DataAnnotations;

namespace PurchaseApi.Models;

public class Purchase
{
    public Guid Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Description { get; set; } = null!;

    public DateOnly TransactionDate { get; set; }

    public decimal AmountUsd { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
