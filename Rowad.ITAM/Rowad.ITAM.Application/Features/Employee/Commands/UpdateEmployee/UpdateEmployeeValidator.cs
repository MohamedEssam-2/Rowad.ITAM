
using FluentValidation;

namespace Rowad.ITAM.Application.Features.Employee.Commands.UpdateEmployee
{
    public class UpdateEmployeeValidator : AbstractValidator<UpdateEmployeeCommand>
    {
        public UpdateEmployeeValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Employee Id must be greater than zero.");

            RuleFor(x => x.EmplyeeNumber)
                .MaximumLength(50)
                .WithMessage("Employee number cannot exceed 50 characters.")
                .Must(x => x == null || !string.IsNullOrWhiteSpace(x))
                .WithMessage("Employee number cannot be empty or whitespace.");

            RuleFor(x => x.JobTitle)
                .MaximumLength(100)
                .WithMessage("Job title cannot exceed 100 characters.")
                .Must(x => x == null || !string.IsNullOrWhiteSpace(x))
                .WithMessage("Job title cannot be empty or whitespace.");

            RuleFor(x => x.HireDate)
                .LessThanOrEqualTo(DateTime.UtcNow.Date)
                .When(x => x.HireDate.HasValue)
                .WithMessage("Hire date cannot be in the future.");

            RuleFor(x => x.DepartmentId)
                .GreaterThan(0)
                .When(x => x.DepartmentId.HasValue)
                .WithMessage("Department Id must be greater than zero.");

            RuleFor(x => x.ManagerId)
                .GreaterThan(0)
                .When(x => x.ManagerId.HasValue)
                .WithMessage("Manager Id must be greater than zero.");

            RuleFor(x => x)
                .Must(x => !(x.RemoveManager && x.ManagerId.HasValue))
                .WithMessage("Cannot assign and remove a manager at the same time.");
        }
    }
}
