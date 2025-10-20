using FluentValidation;
using PurchaseApi.DTOs;

namespace PurchaseApi.Validators;

public class CreatePurchaseDtoValidator : AbstractValidator<CreatePurchaseDto>
{
    public CreatePurchaseDtoValidator()
    {
        RuleFor(x => x.Description).NotEmpty().MaximumLength(50);
        RuleFor(x => x.TransactionDate).NotEmpty().Must(BeAValidDate).WithMessage("TransactionDate must be a valid ISO date (YYYY-MM-DD)");
        RuleFor(x => x.AmountUsd).GreaterThan(0).ScalePrecision(2, 12);
    }

    private bool BeAValidDate(string s)
    {
        return DateOnly.TryParse(s, out _);
    }
}
