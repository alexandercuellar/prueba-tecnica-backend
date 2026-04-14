using Application.Exceptions;
using Application.Interfaces;
using Application.Specifications;
using Application.Wrappers;
using Domain.Entities;
using MediatR;

namespace Application.Features.Students.commands.UpdateStudentCommand
{
    public class UpdateStudentCommand: IRequest<Response<int>>
    {
        public int Id { get; set; } 
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class UpdateStudentContactCommandHandler
    : IRequestHandler<UpdateStudentCommand, Response<int>>
    {
        private readonly IRepositoryAsync<Student> _repository;

        public UpdateStudentContactCommandHandler(IRepositoryAsync<Student> repository)
        {
            _repository = repository;
        }

        public async Task<Response<int>> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await _repository.GetByIdAsync(request.Id);

            if (student == null)
                throw new ApiException("Estudiante no encontrado");

            var emailExists = await _repository
               .FirstOrDefaultAsync(new StudentByEmailSpecification(request.Email, request.Id));

            if (emailExists != null)
                throw new ApiException("Email ya está en uso");

            student.Phone = request.Phone;
            student.Email = request.Email;
            student.Password = request.Password;

            await _repository.UpdateAsync(student);

            return new Response<int>(student.Id);
        }
    }
}
