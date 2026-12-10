using FluentValidation;
using TechToysDomain;

namespace TechToysService.Validators
{
    public class ClienteValidator : AbstractValidator<Cliente>
    {
        public ClienteValidator()
        {
            RuleFor(c => c.Nome)
                .NotEmpty().WithMessage("O nome do cliente é obrigatório.")
                .MaximumLength(100).WithMessage("O nome do cliente deve ter até 100 caracteres.");
            RuleFor(c => c.TipoCliente)
                .IsInEnum().WithMessage("Selecione um tipo de cliente válido (PF ou PJ).");
            RuleFor(c => c.NomeFantasia)
                .MaximumLength(100).WithMessage("O nome fantasia deve ter até 100 caracteres.");
            RuleFor(c => c.CPF)
                .MaximumLength(14).WithMessage("O CPF deve ter até 14 caracteres.");
            RuleFor(c => c.CNPJ)
                .MaximumLength(18).WithMessage("O CNPJ deve ter até 18 caracteres.");
            RuleFor(c => c.Endereco)
                .MaximumLength(200).WithMessage("O endereço deve ter até 200 caracteres.");
            RuleFor(c => c.Numero)
                .MaximumLength(12).WithMessage("O número deve ter até 12 caracteres.");
            RuleFor(c => c.Complemento)
                .MaximumLength(100).WithMessage("O complemento deve ter até 100 caracteres.");
            RuleFor(c => c.Bairro)
                .MaximumLength(100).WithMessage("O bairro deve ter até 100 caracteres.");
            RuleFor(c => c.Cidade)
                .MaximumLength(100).WithMessage("A cidade deve ter até 100 caracteres.");
            RuleFor(c => c.Estado)
                .MaximumLength(2).WithMessage("O estado deve ter 2 caracteres (UF).");
            RuleFor(c => c.CEP)
                .MaximumLength(20).WithMessage("O CEP deve ter até 20 caracteres.");
            RuleFor(c => c.Telefone)
                .MaximumLength(20).WithMessage("O telefone deve ter até 20 caracteres.");
            RuleFor(c => c.Email)
                .MaximumLength(150).WithMessage("O e-mail deve ter até 150 caracteres.")
                .EmailAddress().WithMessage("Informe um e-mail válido.")
                .When(c => !string.IsNullOrWhiteSpace(c.Email));
        }
    }
}
