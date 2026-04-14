using Application.Exceptions;
using Application.Interfaces;
using Application.Wrappers;
using Domain.Entities;
using MediatR;

namespace Application.Features.Students.commands.CreateStudentCommand
{
    public class CreateStudentCommand:IRequest<Response<int>>
    {
        public string FirstName { get; set; }
        public string? SecondName { get; set; }
        public string FirstLastName { get; set; }
        public string? SecondLastName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateTime BirthDate  { get; set; }
        public int ProgramId { get; set; }

    }

    public class CreateStudentCommandHandler : IRequestHandler<CreateStudentCommand, Response<int>>
    {
        private readonly IRepositoryAsync<Student> _repository;

        public CreateStudentCommandHandler(IRepositoryAsync<Student> repository)
        {
            _repository = repository;
        }

        public async Task<Response<int>> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
        {
            var existing = await _repository.ListAsync();
            if (existing.Any(x => x.Email == request.Email))
                throw new ApiException("Email existente");


            var student = new Student
            {
                FirstName = request.FirstName,
                SecondName=request.SecondName,
                FirstLastName=request.FirstLastName,
                SecondLastName=request.SecondLastName,
                Phone = request.Phone,
                Email = request.Email,
                Password = request.Password,
                BirthDate = request.BirthDate,
                ProgramId = request.ProgramId,
                Status=1,
                Created= DateTime.Now
            };
            var data = await _repository.AddAsync(student);
            return new Response<int>(data.Id);
        }
    }
}
