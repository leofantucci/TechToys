using FluentValidation;
using TechToysDomain;

namespace TechToysService.Validators
{
    public class ProdutoValidator : AbstractValidator<Produto>
    {
        public ProdutoValidator()
        {
            RuleFor(p => p.Nome)
                .NotEmpty().WithMessage("O nome do produto é obrigatório.")
                .MaximumLength(100).WithMessage("O nome do produto deve ter até 100 caracteres.");
            RuleFor(p => p.Valor_Venda)
                .GreaterThanOrEqualTo(0).WithMessage("O valor de venda deve ser válido e não negativo.");
            RuleFor(p => p.Composicao)
                .NotEmpty().WithMessage("Adicione peças válidas à composição do produto.");
            RuleForEach(p => p.Composicao)
                .Must(x => x.Quantidade > 0).WithMessage("A quantidade de cada peça deve ser maior que zero.")
                .Must(x => x.Peca == null || x.Peca.Ativo).WithMessage(x => "A composição possui peça inativa.");
        }
    }
}
