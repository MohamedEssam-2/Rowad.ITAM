using FluentValidation;

namespace Rowad.ITAM.Application.Features.Authentication.Register;

public sealed class RegisterValidator : AbstractValidator<RegisterCommand>
{
    public RegisterValidator()
    {
        RuleFor(command => command.FullName)
            .NotEmpty()
            .MaximumLength(150)
            .WithMessage("Full name is required and must not exceed 150 characters.");

        RuleFor(command => command.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256)
            .WithMessage("A valid email address is required.");

        RuleFor(command => command.Password)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(128)
            .WithMessage("Password must be between 8 and 128 characters.");


        RuleFor(command => command.PhoneNumber)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(12)
            .WithMessage("Phone number must be a valid international phone number.")
            .Matches(@"^[0-9]+$")
            .WithMessage("Employee number must contain digits only.");

        RuleFor(command => command.EmployeeNumber)
            .MinimumLength(1)
            .MaximumLength(50);

        RuleFor(command => command.JobTitle)
            .MaximumLength(150)
            .When(command => !string.IsNullOrWhiteSpace(command.JobTitle))
            .WithMessage("Job title must not exceed 150 characters.");

        RuleFor(command => command.DepartmentId)
            .GreaterThan(0)
            .WithMessage("Department is required.");

        RuleFor(command => command.ManagerId)
            .GreaterThan(0)
            .When(command => command.ManagerId.HasValue)
            .WithMessage("Manager ID must be greater than zero.");

        RuleFor(command => command.HireDate)
            .LessThanOrEqualTo(DateTime.UtcNow.Date)
            .When(command => command.HireDate.HasValue)
            .WithMessage("Hire date cannot be in the future.");
    }
}