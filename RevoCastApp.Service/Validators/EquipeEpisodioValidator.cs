using FluentValidation;
using RevoCastApp.Domain.Entities;

namespace RevoCastApp.Service.Validators
{
    public class EquipeEpisodioValidator : AbstractValidator<EquipeEpisodio>
    {
        public EquipeEpisodioValidator()
        {
            RuleFor(ee => ee.funcao)
                .NotEmpty().WithMessage("Informe a função do membro no episódio.")
                .MaximumLength(50).WithMessage("A função deve ter no máximo 50 caracteres.");

            RuleFor(ee => ee.membro)
                .NotNull().WithMessage("Selecione o membro da equipe.");
        }
    }
}