using FluentValidation;
using RestApi.Entities.dto;

namespace RestApi.Validators;

public class CreateReservationDtoValidator : AbstractValidator<CreateReservationDto>
{
    public CreateReservationDtoValidator()
    {
        RuleFor(x => x.RoomId)
            .GreaterThan(0).WithMessage("L'identifiant de la salle doit être valide.");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("La date de début est requise.");

        RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("La date de fin est requise.")
            .GreaterThan(x => x.StartDate).WithMessage("La date de fin doit être postérieure à la date de début.");
    }
}
