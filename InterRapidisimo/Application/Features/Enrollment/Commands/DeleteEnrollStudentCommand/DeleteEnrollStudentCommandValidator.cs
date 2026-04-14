using FluentValidation;

namespace Application.Features.Enrollment.Commands.DeleteEnrollStudentCommand
{
    public class DeleteEnrollStudentCommandValidator : AbstractValidator<DeleteEnrollStudentCommand>
    {
        public DeleteEnrollStudentCommandValidator()
        {
            RuleFor(x => x.StudentId)
                .GreaterThan(0)
                .WithMessage("El StudentId debe ser mayor a 0");

            RuleFor(x => x.SubjectId)
                .GreaterThan(0)
                .WithMessage("El SubjectId debe ser mayor a 0");
        }
    }
}
