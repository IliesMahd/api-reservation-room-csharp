using FluentValidation;
using RestApi.Entities.dto;

namespace RestApi.Validators;

public class CreateRoomDtoValidator : AbstractValidator<CreateRoomDto>
{
    public CreateRoomDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Le nom de la salle est requis.")
            .MaximumLength(200).WithMessage("Le nom de la salle ne peut pas dépasser 200 caractères.");

        RuleFor(x => x.Capacity)
            .GreaterThan(0).WithMessage("La capacité doit être supérieure à 0.");
    }
}
