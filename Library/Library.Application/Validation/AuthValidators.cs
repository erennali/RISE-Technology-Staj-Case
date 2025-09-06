using FluentValidation;
using Library.Application.DTOs;

namespace Library.Application.Validation;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("E-posta adresi zorunludur")
            .EmailAddress()
            .WithMessage("Geçerli bir e-posta adresi giriniz")
            .MaximumLength(200)
            .WithMessage("E-posta adresi 200 karakterden uzun olamaz");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Şifre alanı zorunludur")
            .MinimumLength(8)
            .WithMessage("Şifre en az 8 karakter olmalıdır")
            .MaximumLength(100)
            .WithMessage("Şifre en fazla 100 karakter olabilir");
    }
}

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("E-posta adresi zorunludur")
            .EmailAddress()
            .WithMessage("Geçerli bir e-posta adresi giriniz")
            .MaximumLength(200)
            .WithMessage("E-posta adresi 200 karakterden uzun olamaz");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Şifre alanı zorunludur")
            .MinimumLength(8)
            .WithMessage("Şifre en az 8 karakter olmalıdır")
            .MaximumLength(100)
            .WithMessage("Şifre en fazla 100 karakter olabilir")
            .Must(password => !string.IsNullOrEmpty(password) && password.Any(char.IsLower))
            .WithMessage("Şifre en az bir küçük harf içermelidir (a-z)")
            .Must(password => !string.IsNullOrEmpty(password) && password.Any(char.IsUpper))
            .WithMessage("Şifre en az bir büyük harf içermelidir (A-Z)")
            .Must(password => !string.IsNullOrEmpty(password) && password.Any(char.IsDigit))
            .WithMessage("Şifre en az bir rakam içermelidir (0-9)")
            .Must(password => !string.IsNullOrEmpty(password) && password.Intersect("@$!%*?&").Any())
            .WithMessage("Şifre en az bir özel karakter içermelidir (@$!%*?&)");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.Password)
            .WithMessage("Şifreler eşleşmiyor");

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("Ad alanı zorunludur")
            .MaximumLength(100)
            .WithMessage("Ad alanı 100 karakterden uzun olamaz");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("Soyad alanı zorunludur")
            .MaximumLength(100)
            .WithMessage("Soyad alanı 100 karakterden uzun olamaz");

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(20)
            .When(x => !string.IsNullOrEmpty(x.PhoneNumber))
            .WithMessage("Telefon numarası 20 karakterden uzun olamaz");

        RuleFor(x => x.UserType)
            .Must(x => new[] { "Member", "Librarian" }.Contains(x))
            .WithMessage("Kullanıcı tipi 'Member' veya 'Librarian' olmalıdır");
    }
}

public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
{
    public ChangePasswordRequestValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty()
            .WithMessage("Current password is required");

        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(100)
            .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]")
            .WithMessage("New password must contain at least one uppercase letter, one lowercase letter, one number and one special character");

        RuleFor(x => x.ConfirmNewPassword)
            .Equal(x => x.NewPassword)
            .WithMessage("New passwords do not match");
    }
}

public class ForgotPasswordRequestValidator : AbstractValidator<ForgotPasswordRequest>
{
    public ForgotPasswordRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(200)
            .WithMessage("Valid email is required and cannot exceed 200 characters");
    }
}

public class ResetPasswordRequestValidator : AbstractValidator<ResetPasswordRequest>
{
    public ResetPasswordRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(200)
            .WithMessage("Valid email is required and cannot exceed 200 characters");

        RuleFor(x => x.Token)
            .NotEmpty()
            .WithMessage("Reset token is required");

        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(100)
            .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]")
            .WithMessage("New password must contain at least one uppercase letter, one lowercase letter, one number and one special character");

        RuleFor(x => x.ConfirmNewPassword)
            .Equal(x => x.NewPassword)
            .WithMessage("New passwords do not match");
    }
}

public class UpdateUserProfileRequestValidator : AbstractValidator<UpdateUserProfileRequest>
{
    public UpdateUserProfileRequestValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("First name is required and cannot exceed 100 characters");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .MaximumLength(100)
            .WithMessage("Last name is required and cannot exceed 100 characters");

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(20)
            .When(x => !string.IsNullOrEmpty(x.PhoneNumber))
            .WithMessage("Phone number cannot exceed 20 characters");
    }
}

