using FluentValidation;
using TechToysDomain;

namespace TechToysService.Validators
{
    public class ImpressoraValidator : AbstractValidator<Impressora>
    {
        public ImpressoraValidator()
        {
            RuleFor(i => i.Nome)
                .NotEmpty().WithMessage("O nome é obrigatório.")
                .MaximumLength(100).WithMessage("O nome deve ter até 100 caracteres.");
            RuleFor(i => i.Modelo)
                .NotEmpty().WithMessage("O modelo é obrigatório.")
                .MaximumLength(100).WithMessage("O modelo deve ter até 100 caracteres.");
            RuleFor(i => i.Kwh)
                .GreaterThan(0).WithMessage("O consumo (kWh) deve ser maior que zero.");
        }
    }
}
