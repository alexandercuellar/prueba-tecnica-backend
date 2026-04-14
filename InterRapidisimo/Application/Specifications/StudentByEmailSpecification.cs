using Ardalis.Specification;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Specifications
{
    public class StudentByEmailSpecification:Specification<Student>
    {
        public StudentByEmailSpecification(string email, int id)
        {
            Query.Where(x => x.Email == email && x.Id != id);
        }
    }
}
