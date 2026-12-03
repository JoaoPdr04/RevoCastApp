using FluentValidation;
using RevoCastApp.Domain.Entities;

public class ParticipacaoConvidadoValidator : AbstractValidator<ParticipacaoConvidado>
{
    public ParticipacaoConvidadoValidator()
    {
        RuleFor(pc => pc.status)
            .NotEmpty().WithMessage("Informe o status do corte.");

        RuleFor(pc => pc.episodio)
            .NotNull().WithMessage("Selecione o episódio deste convidado.");

        RuleFor(pc => pc.convidado)
            .NotNull().WithMessage("Selecione o convidado deste episódio.");
    }
}