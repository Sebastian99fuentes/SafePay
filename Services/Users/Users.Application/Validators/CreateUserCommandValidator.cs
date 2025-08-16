using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Users.Application.Commands;

namespace Users.Application.Validators
{
    public class CreateUserCommandValidator :AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
        {
            RuleFor(x => x.Nombre)
               .NotEmpty().WithMessage("El nombre es obligatorio.")
               .MaximumLength(50).WithMessage("El nombre no puede exceder los 50 caracteres.")
               .NotDefaultText().WithMessage("El nombre no puede ser un texto por defecto como 'string', 'test', etc.");
            RuleFor(x => x.Apellido)
                .NotEmpty().WithMessage("El apellido es obligatorio.")
                .MaximumLength(50).WithMessage("El apellido no puede exceder los 50 caracteres.")
                .NotDefaultText().WithMessage("El apellido no puede ser un texto por defecto como 'string', 'test', etc.");
            RuleFor(x => x.Cedula)
                .NotEmpty().WithMessage("La cédula es obligatoria.")
                .MaximumLength(20).WithMessage("La cédula no puede exceder los 20 caracteres.")
                .NotDefaultText().WithMessage("La cédula no puede ser un texto por defecto como 'string', 'test', etc.");
            RuleFor(x => x.Email)
                .EmailAddress().WithMessage("El formato del correo electrónico es inválido.")
                .MaximumLength(100).WithMessage("El correo electrónico no puede exceder los 100 caracteres.")
                .NotDefaultText().WithMessage("El correo electrónico no puede ser un texto por defecto como 'string', 'test', etc.");
            RuleFor(x => x.Telefono)
                .MaximumLength(15).WithMessage("El teléfono no puede exceder los 15 caracteres.")
                .NotDefaultText().WithMessage("El teléfono no puede ser un texto por defecto como 'string', 'test', etc.");
            RuleFor(x => x.Provincia)
                .MaximumLength(50).WithMessage("La provincia no puede exceder los 50 caracteres.")
                .NotDefaultText().WithMessage("La provincia no puede ser un texto por defecto como 'string', 'test', etc.");
            RuleFor(x => x.DataNascimento)
                .LessThanOrEqualTo(DateTime.Now).WithMessage("La fecha de nacimiento no puede ser futura.");
        }
    }
}
