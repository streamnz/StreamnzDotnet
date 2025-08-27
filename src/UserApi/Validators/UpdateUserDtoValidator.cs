using FluentValidation;
using UserApi.DTOs;

namespace UserApi.Validators;

public class UpdateUserDtoValidator : AbstractValidator<UpdateUserDto>
{
    public UpdateUserDtoValidator()
    {
        When(x => !string.IsNullOrEmpty(x.Username), () => {
            RuleFor(x => x.Username)
                .Length(3, 100).WithMessage("Username must be between 3 and 100 characters")
                .Matches("^[a-zA-Z0-9_]+$").WithMessage("Username can only contain letters, numbers, and underscores");
        });

        When(x => !string.IsNullOrEmpty(x.Email), () => {
            RuleFor(x => x.Email)
                .EmailAddress().WithMessage("Invalid email format")
                .MaximumLength(255).WithMessage("Email cannot exceed 255 characters");
        });

        When(x => !string.IsNullOrEmpty(x.Password), () => {
            RuleFor(x => x.Password)
                .MinimumLength(8).WithMessage("Password must be at least 8 characters long")
                .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter")
                .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter")
                .Matches("[0-9]").WithMessage("Password must contain at least one number");
        });

        When(x => x.Score.HasValue, () => {
            RuleFor(x => x.Score)
                .GreaterThanOrEqualTo(0).WithMessage("Score must be non-negative");
        });

        When(x => !string.IsNullOrEmpty(x.WalletAddress), () => {
            RuleFor(x => x.WalletAddress)
                .MaximumLength(255).WithMessage("Wallet address cannot exceed 255 characters");
        });

        When(x => !string.IsNullOrEmpty(x.WalletType), () => {
            RuleFor(x => x.WalletType)
                .MaximumLength(50).WithMessage("Wallet type cannot exceed 50 characters");
        });
    }
} 