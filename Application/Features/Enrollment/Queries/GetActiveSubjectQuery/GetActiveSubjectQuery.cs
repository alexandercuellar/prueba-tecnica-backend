using Application.DTOs;
using Application.Interfaces;
using Application.Specifications;
using Application.Wrappers;
using Domain.Entities;
using MediatR;

namespace Application.Features.Enrollment.Queries.GetActiveSubjectQuery
{
    public class GetActiveSubjectQuery:IRequest<Response<List<SubjectDto>>>
    {

    }
    public class GetActiveSubjectsQueryHandler : IRequestHandler<GetActiveSubjectQuery, Response<List<SubjectDto>>>
    {
        private readonly IRepositoryAsync<Subject> _repository;

        public GetActiveSubjectsQueryHandler(IRepositoryAsync<Subject> repository)
        {
            _repository = repository;
        }


        public async Task<Response<List<SubjectDto>>> Handle(GetActiveSubjectQuery request, CancellationToken cancellationToken)
        {
            var result = await _repository.ListAsync(new ActiveSubjectsSpecification());

            return new Response<List<SubjectDto>>(result);
        }
    }

}
