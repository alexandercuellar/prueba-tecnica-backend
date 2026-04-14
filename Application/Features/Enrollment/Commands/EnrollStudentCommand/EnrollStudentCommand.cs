using Application.Exceptions;
using Application.Interfaces;
using Application.Wrappers;
using Domain.Entities;
using MediatR;

namespace Application.Features.Enrollment.Commands.EnrollStudentCommand
{
    public class EnrollStudentCommand : IRequest<Response<string>>
    {
        public int StudentId { get; set; }
        public List<int> SubjecIds { get; set; } = new();
    }

    public class EnrollStudentCommandHandler : IRequestHandler<EnrollStudentCommand, Response<string>>
    {

        public readonly IRepositoryAsync<Student> _studentRepository;
        public readonly IRepositoryAsync<Subject> _subjectRepository;
        public readonly IRepositoryAsync<StudentSubject> _studentSubjectRepository;

        public EnrollStudentCommandHandler(IRepositoryAsync<Student> studentRepository,
            IRepositoryAsync<StudentSubject> studentSubjectRepository, IRepositoryAsync<Subject> subjectRepository)
        {
            _studentRepository = studentRepository;
            _subjectRepository = subjectRepository;
            _studentSubjectRepository = studentSubjectRepository;
        }


        public async Task<Response<string>> Handle(EnrollStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetByIdAsync(request.StudentId);

            if (student == null)
                throw new ApiException("Estudiante no encontrado");

            var allSubjects = await _subjectRepository.ListAsync();

            var selectedSubjects = allSubjects
                .Where(s => request.SubjecIds.Contains(s.Id))
                .ToList();

            if (selectedSubjects.Count != request.SubjecIds.Count)
                 throw new ApiException("Materia no existente");


            var duplicatedProfessor = selectedSubjects
                .GroupBy(s => s.ProfessorId)
                .Any(x => x.Count() > 1);

            if (duplicatedProfessor)
            {
                return new Response<string>
                {
                    Succeeded = false,
                    Message = "No se pueden matricular las asignaturas del mismo docente"
                };
            }

            var existing = await _studentSubjectRepository.ListAsync();

            var studentAll = existing
            .Where(x => x.StudentId == request.StudentId)
            .ToList();

            var studentActive = studentAll
                .Where(x => x.Status == 1)
                .ToList();

            var studentInactive = studentAll
                .Where(x => x.Status == 0)
                .ToList();

            var alreadyEnrolled = studentActive
           .Select(x => x.SubjectId)
           .ToList();

            if (selectedSubjects.Any(x => alreadyEnrolled.Contains(x.Id)))
                 throw new ApiException("Estudiante ya matriculado en una de estas asignaturas");

            if (studentActive.Count + request.SubjecIds.Count > 3)
            {
                return new Response<string>
                {
                    Succeeded = false,
                    Message = "No puede matricular más de 3 materias"
                };
            }

            var newEnrollments = new List<StudentSubject>();

            foreach (var subject in selectedSubjects)
            {
                var inactive = studentInactive
                    .FirstOrDefault(x => x.SubjectId == subject.Id);

                if (inactive != null)
                {
                    inactive.Status = 1;
                    inactive.LastModified = DateTime.UtcNow;
                }
                else
                {
                    newEnrollments.Add(new StudentSubject
                    {
                        StudentId = request.StudentId,
                        SubjectId = subject.Id,
                        Status = 1,
                        Created = DateTime.UtcNow
                    });
                }
            }

            if (newEnrollments.Any())
                await _studentSubjectRepository.AddRangeAsync(newEnrollments);

            await _studentSubjectRepository.SaveChangesAsync();

            return new Response<string>
            {
                Succeeded = true,
                Message = "Inscriptición Exitosa"
            };


        }
    }
}
