using FluentValidation;
using Gio.Residents.Model;

namespace Gio.Residents.Api.Validators;

public sealed class ResidentModelValidator : AbstractValidator<ResidentModel>
{
    public ResidentModelValidator()
    {
        RuleFor(resident => resident.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(resident => resident.Type)
            .IsInEnum();
    }
}
