using FluentValidation;
using TechToysDomain;

namespace TechToysService.Validators
{
    public class VendaValidator : AbstractValidator<Venda>
    {
        public VendaValidator()
        {
            RuleFor(v => v.Cliente)
                .NotNull().WithMessage("Selecione um cliente válido.");
            RuleFor(v => v.ItensVenda)
                .NotEmpty().WithMessage("Adicione pelo menos um produto à venda.");
            RuleForEach(v => v.ItensVenda)
                .Must(i => i.ProdutoId > 0 && i.Quantidade > 0)
                .WithMessage("Todos os produtos devem estar selecionados e possuir quantidade maior que zero.");
            RuleForEach(v => v.EmbalagensVenda)
                .Must(e => e.EmbalagemId > 0 && e.Quantidade > 0)
                .WithMessage("Todas as embalagens adicionadas devem estar selecionadas e possuir quantidade maior que zero.");
        }
    }
}
