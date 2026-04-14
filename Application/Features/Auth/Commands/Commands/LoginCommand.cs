using Application.DTOs;
using Application.Exceptions;
using Application.Interfaces;
using Application.Wrappers;
using Domain.Entities;
using MediatR;

namespace Application.Features.Auth.Commands.Commands
{
    public class LoginCommand:IRequest<Response<AuthResponse>>
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class LoginCommandHandler : IRequestHandler<LoginCommand, Response<AuthResponse>>
    {

        private readonly IRepositoryAsync<Student> _repository;
        private readonly IJwtService _jwtService;

        public LoginCommandHandler(
            IRepositoryAsync<Student> repository,
            IJwtService jwtService
            )
        {
            _repository = repository;
            _jwtService = jwtService;
        }

        public async Task<Response<AuthResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var student = (await _repository.ListAsync())
            .FirstOrDefault(x => x.Email == request.Email && x.Password == request.Password);
            if (student == null)
                throw new ApiException("Credenciales incorrectas");
            var token= _jwtService.GenerateToken(student);

            var response = new AuthResponse
            {
                Id = student.Id,
                Email = request.Email,
                Token = token
            };
            return new Response<AuthResponse>(response);
        }
    }
}
