using FluentValidation;
using TechToysDomain;

namespace TechToysService.Validators
{
    public class MateriaPrimaValidator : AbstractValidator<MateriaPrima>
    {
        public MateriaPrimaValidator()
        {
            RuleFor(m => m.Nome)
                .NotEmpty().WithMessage("O nome da matéria-prima é obrigatório.")
                .MaximumLength(100).WithMessage("O nome deve ter até 100 caracteres.");
            RuleFor(m => m.Peso_compra)
                .GreaterThan(0).WithMessage("O peso de compra deve ser maior que zero.");
            RuleFor(m => m.Preco_compra)
                .GreaterThanOrEqualTo(0).WithMessage("O preço de compra deve ser válido e não negativo.");
            RuleFor(m => m.Fornecedor)
                .NotNull().WithMessage("Selecione um fornecedor válido.");
        }
    }
}
