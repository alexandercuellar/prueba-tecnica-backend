using Ardalis.Specification;
using Domain.Entities;

namespace Application.Specifications
{
    public class StudentWithDetailsSpecification : Specification<Student>
    {
        public StudentWithDetailsSpecification()
        {
            Query
                .Include(x => x.Program)
                .Include(x => x.StudentSubjects)
                .ThenInclude(p => p.Subject);
        }
    }
}
