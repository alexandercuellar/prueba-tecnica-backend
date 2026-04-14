using Application.Exceptions;
using Application.Interfaces;
using Application.Wrappers;
using Domain.Entities;
using MediatR;

namespace Application.Features.Enrollment.Commands.DeleteEnrollStudentCommand
{
    public class DeleteEnrollStudentCommand : IRequest<Response<string>>
    {
        public int StudentId { get; set; }
        public int SubjectId { get; set; }
    }

    public class DeleteEnrollmentCommandHandler : IRequestHandler<DeleteEnrollStudentCommand, Response<string>>
    {
        private readonly IRepositoryAsync<StudentSubject> _repository;
        public DeleteEnrollmentCommandHandler(IRepositoryAsync<StudentSubject> repository)
        {
            _repository = repository;
        }

        public async Task<Response<string>> Handle(DeleteEnrollStudentCommand request, CancellationToken cancellationToken)
        {
            var enrollments = await _repository.ListAsync();

            var enrollment = enrollments
                .FirstOrDefault(x => x.StudentId == request.StudentId
                && x.SubjectId == request.SubjectId
                && x.Status == 1);

            if (enrollment == null)
                throw new ApiException("No existe inscripción.");

            enrollment.Status = 0;
            enrollment.LastModified = DateTime.UtcNow;
            await _repository.UpdateAsync(enrollment);
            return new Response<string>
            {
                Succeeded = true,
                Message = "Materia Eliminada"
            };
        }
    }

}
