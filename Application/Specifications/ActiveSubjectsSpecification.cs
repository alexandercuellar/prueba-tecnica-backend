using Application.DTOs;
using Ardalis.Specification;
using Domain.Entities;

namespace Application.Specifications
{
    public class ActiveSubjectsSpecification : Specification<Subject, SubjectDto>
    {

        public ActiveSubjectsSpecification()
        {
            Query
             .Where(s => s.Status == 1)
             .Select(s => new SubjectDto
             {
                 Name = s.Name,
                 Credits = s.Credits,
                 Code = s.Code,
                 id = s.Id,
                 IdTeacher=s.ProfessorId
             });
        }
    }
}
