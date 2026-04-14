using Ardalis.Specification;
using Domain.Entities;

namespace Application.Specifications
{
    public class StudentByEmailSpecification : Specification<Student>
    {
        public StudentByEmailSpecification(string email, int id)
        {
            Query.Where(x => x.Email == email && x.Id != id);
        }
    }
}
