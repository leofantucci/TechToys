using FluentValidation;
using TechToysDomain;

namespace TechToysService.Validators
{
    public class PecaValidator : AbstractValidator<Peca>
    {
        public PecaValidator()
        {
            RuleFor(p => p.Nome)
                .NotEmpty().WithMessage("O nome da peça é obrigatório.")
                .MaximumLength(100).WithMessage("O nome da peça deve ter até 100 caracteres.");
            RuleFor(p => p.Impressora)
                .NotNull().WithMessage("Selecione uma impressora válida.");
            RuleFor(p => p.Peso_Impressao)
                .InclusiveBetween(0.001, 100000).WithMessage("Informe um peso total de impressão válido.");
            RuleFor(p => p.Tempo_Impressao)
                .GreaterThan(0).LessThanOrEqualTo(1000000).WithMessage("Informe um tempo de impressão válido.");
            RuleFor(p => p.largura)
                .GreaterThan(0).LessThanOrEqualTo(100000).WithMessage("Informe uma largura válida para a peça.");
            RuleFor(p => p.comprimento)
                .GreaterThan(0).LessThanOrEqualTo(100000).WithMessage("Informe um comprimento válido para a peça.");
            RuleFor(p => p.altura)
                .GreaterThan(0).LessThanOrEqualTo(100000).WithMessage("Informe uma altura válida para a peça.");
            RuleFor(p => p.MateriasPrimas)
                .NotEmpty().WithMessage("Adicione pelo menos uma matéria-prima à peça.")
                .Must(m => m.Count <= 50).WithMessage("A peça pode ter no máximo 50 matérias-primas.")
                .Must(m => m.Select(x => x.MateriaPrimaId).Distinct().Count() == m.Count)
                    .WithMessage("Não selecione a mesma matéria-prima mais de uma vez.");
            RuleForEach(p => p.MateriasPrimas)
                .Must(x => x.Peso > 0 && x.Peso <= 100000)
                .WithMessage("Cada matéria-prima deve ter peso maior que zero.");
            RuleFor(p => p)
                .Must(p => Math.Abs(p.MateriasPrimas.Sum(x => x.Peso) - p.Peso_Impressao) <= 0.001)
                .When(p => p.MateriasPrimas.Count > 0)
                .WithMessage(p => $"A soma dos pesos das matérias-primas ({p.MateriasPrimas.Sum(x => x.Peso):N3} g) deve ser igual ao peso total ({p.Peso_Impressao:N3} g).");
        }
    }
}
