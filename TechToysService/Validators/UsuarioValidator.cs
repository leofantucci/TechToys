using FluentValidation;
using TechToysDomain;

namespace TechToysService.Validators
{
    public class UsuarioValidator : AbstractValidator<Usuario>
    {
        public UsuarioValidator()
        {
            RuleFor(u => u.Login)
                .NotEmpty().WithMessage("Informe um login válido.")
                .MaximumLength(100).WithMessage("O login deve ter até 100 caracteres.");
            RuleFor(u => u.Role)
                .Must(r => r is "admin" or "gerente" or "funcionario").WithMessage("Cargo inválido.");
        }
    }
}
