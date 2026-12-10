using FluentValidation;
using TechToysDomain;

namespace TechToysService.Validators
{
    public class EmbalagemValidator : AbstractValidator<Embalagem>
    {
        public EmbalagemValidator()
        {
            RuleFor(e => e.Nome)
                .NotEmpty().WithMessage("O nome da embalagem é obrigatório.")
                .MaximumLength(100).WithMessage("O nome deve ter até 100 caracteres.");
            RuleFor(e => e.Preco)
                .GreaterThanOrEqualTo(0).WithMessage("O preço deve ser um valor válido e não negativo.");
            RuleFor(e => e.largura)
                .GreaterThanOrEqualTo(0).WithMessage("A largura deve ser um valor válido e não negativo.");
            RuleFor(e => e.comprimento)
                .GreaterThanOrEqualTo(0).WithMessage("O comprimento deve ser um valor válido e não negativo.");
            RuleFor(e => e.altura)
                .GreaterThanOrEqualTo(0).WithMessage("A altura deve ser um valor válido e não negativo.");
        }
    }
}
