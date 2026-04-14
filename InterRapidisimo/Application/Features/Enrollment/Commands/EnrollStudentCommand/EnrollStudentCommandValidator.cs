using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Enrollment.Commands.EnrollStudentCommand
{
    public class EnrollStudentCommandValidator:AbstractValidator<EnrollStudentCommand>
    {

        public EnrollStudentCommandValidator()
        {
            RuleFor(x => x.StudentId)
                .GreaterThan(0)
                .WithMessage("El StudenId debe ser mayor a 0");

            RuleFor(x => x.SubjecIds)
                .NotNull()
                .WithMessage("Los SubjecIds no pueden ser nulos")
                .NotEmpty()
                .WithMessage("Se debe seleccionar al menos una de las asignaturas.");

            RuleFor(x => x.SubjecIds.Count)
                .LessThanOrEqualTo(3)
                .When(x=>x.SubjecIds!=null)
                .WithMessage("Solo se permite matricular un máximo de 3 materias.");

            RuleFor(x => x.SubjecIds)
                .NotNull()
                .Must(ids=>ids.Distinct().Count()==ids.Count)
                .WithMessage("No se permiten materias repetidas.");
        }
    }
}
