using Application.Interfaces;
using Application.Specifications;
using Application.Wrappers;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Students.Queries.GetSubjectClassmatesQuery
{
    public class GetSubjectClassmatesQuery:IRequest<Response<List<string>>>
    {
        public int SubjectId { get; set; }
    }

    public class GetSubjectClassmatesQueryHandler : IRequestHandler<GetSubjectClassmatesQuery, Response<List<string>>>
    {

        private readonly IRepositoryAsync<Student> _repository;
        private readonly IMapper _mapper;
        public GetSubjectClassmatesQueryHandler(
            IRepositoryAsync<Student> repository,
            IMapper mapper)
        {
            this._repository = repository;
            this._mapper = mapper;
        }

        public async Task<Response<List<string>>> Handle(GetSubjectClassmatesQuery request, CancellationToken cancellationToken)
        {
            var students = await _repository.ListAsync(new StudentWithDetailsSpecification());

            var classMates= students
                .Where(x=>x.StudentSubjects.Any(x=>x.SubjectId == request.SubjectId && x.Status ==1))
                .Select(x => $"{x.FirstName} {x.FirstLastName}")
                .Distinct()
                .ToList();
            return new Response<List<string>>(classMates);
        }
    }
}
