using System.ComponentModel.DataAnnotations;

namespace PurchaseApi.DTOs;

public class CreatePurchaseDto
{
    [Required]
    [StringLength(50, ErrorMessage = "Description must be 50 characters or fewer")]
    public string Description { get; set; } = null!;

    [Required]
    public string TransactionDate { get; set; } = null!; // ISO date string

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be positive")]
    public decimal AmountUsd { get; set; }
}
