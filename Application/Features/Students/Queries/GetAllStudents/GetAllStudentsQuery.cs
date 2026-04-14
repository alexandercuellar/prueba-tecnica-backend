using Application.DTOs;
using Application.Interfaces;
using Application.Specifications;
using Application.Wrappers;
using Domain.Entities;
using MediatR;

namespace Application.Features.Students.Queries.GetAllStudents
{
    public class GetAllStudentsQuery:IRequest<Response<List<StudentDto>>>
    {
    }

    public class GetAllStudentsQueryHandler : IRequestHandler<GetAllStudentsQuery, Response<List<StudentDto>>>
    {
        private readonly IRepositoryAsync<Student> _repository;

        public GetAllStudentsQueryHandler(IRepositoryAsync<Student> repository)
        {
            _repository = repository;
        }

        public async Task<Response<List<StudentDto>>> Handle(GetAllStudentsQuery request, CancellationToken cancellationToken)
        {
            var students = await _repository.ListAsync(new StudentWithDetailsSpecification());

            var result = students
                .Where(student => student.StudentSubjects.Any(x => x.Status == 1))
                .Select(student => new StudentDto{
              FullName= $"{student.FirstName} {student.FirstLastName ?? ""} {student.SecondName} {student.SecondLastName ?? ""}".Trim(),

              Subjects=string.Join(" - ",
              student.StudentSubjects
              .Where(x=>x.Status ==1)
              .Select(x=>x.Subject.Name)
              ),

              TotalCreditos=student.StudentSubjects
              .Where(x=>x.Status==1)
              .Sum(x=>x.Subject.Credits),
              ProgramaName=student.Program.Name
            }).ToList();
            return new Response<List<StudentDto>>(result);
        }
    }
}
