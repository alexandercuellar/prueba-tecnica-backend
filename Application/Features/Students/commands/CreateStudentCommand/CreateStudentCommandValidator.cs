using FluentValidation;

namespace Application.Features.Students.commands.CreateStudentCommand
{
    public class CreateStudentCommandValidator:AbstractValidator<CreateStudentCommand>
    {
        public CreateStudentCommandValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("El FirstName es obligatorio");

            RuleFor(x => x.FirstLastName)
                .NotEmpty().WithMessage("El FirstLastName es obligatorio");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("El Email es obligatorio")
                .EmailAddress().WithMessage("El Email es invalido");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("El Password es obligatorio")
                .MinimumLength(6).WithMessage("La contraseña debe tener como minimo 6 caracteres");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("El Phone es obligatorio");
            RuleFor(x => x.ProgramId)
                .GreaterThan(0).WithMessage("El ProgramId debe ser mayor a 0");
        }
    }
}
