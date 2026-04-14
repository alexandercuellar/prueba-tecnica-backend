using Application.DTOs;
using Application.Exceptions;
using Application.Interfaces;
using Application.Specifications;
using Application.Wrappers;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Students.Queries.GetStudentSubjectsQuery
{
    public class GetStudentSubjectsQuery : IRequest<Response<List<StudentSubjectDto>>>
    {
        public int StudentId { get; set; }
    }

    public class GetStudentSubjectsQueryHandler : IRequestHandler<GetStudentSubjectsQuery, Response<List<StudentSubjectDto>>>
    {
        private readonly IRepositoryAsync<Student> _repositoryAsync;
        private readonly IMapper _mapper;
        public GetStudentSubjectsQueryHandler(IRepositoryAsync<Student> repositoryAsync, IMapper _mapper)
        {
            this._repositoryAsync = repositoryAsync;
            this._mapper = _mapper;
        }


        async Task<Response<List<StudentSubjectDto>>> IRequestHandler<GetStudentSubjectsQuery, Response<List<StudentSubjectDto>>>.Handle(GetStudentSubjectsQuery request, CancellationToken cancellationToken)
        {
            var students = await _repositoryAsync.ListAsync(new StudentWithDetailsSpecification());
            var student= students.FirstOrDefault(x=>x.Id == request.StudentId);

            if (student == null)
                throw new ApiException("El estudiante no se encuentra en el sistema");


            var subjects = student.StudentSubjects
                .Where(x=>x.Status==1)
                .Select(x=>x.Subject)
                .ToList();

            var  result = _mapper.Map<List<StudentSubjectDto>>(subjects);
            return new Response<List<StudentSubjectDto>>(result);
        }
    }
}
