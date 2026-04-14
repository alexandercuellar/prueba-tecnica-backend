using Application.Features.Enrollment.Queries.GetActiveSubjectQuery;
using Application.Features.Students.commands.CreateStudentCommand;
using Application.Features.Students.commands.UpdateStudentCommand;
using Application.Features.Students.Queries.GetAllStudents;
using Application.Features.Students.Queries.GetStudentSubjectsQuery;
using Application.Features.Students.Queries.GetSubjectClassmatesQuery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class StudentController : BaseApiController
    {
        [HttpPost("Register")]
        public async Task<IActionResult> PostStudent([FromBody] CreateStudentCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await Mediator.Send(new GetAllStudentsQuery()));
        }

        [Authorize]
        [HttpGet("{id}/subjects")]
        public async Task<IActionResult> GetAllSubjects(int id)
        {
            return Ok(await Mediator.Send(new GetStudentSubjectsQuery
            {
                StudentId = id
            }));
        }

        [HttpGet("subjects/{subjectId}/classmates")]
        public async Task<IActionResult> GetClassmates(int subjectId)
        {
            return Ok(await Mediator.Send(new GetSubjectClassmatesQuery
            {
                SubjectId = subjectId
            }));
        }

        [HttpGet("active-subjects")]
        public async Task<IActionResult> GetActiveSubjects()
        {
            return Ok(await Mediator.Send(new GetActiveSubjectQuery()));
        }

        [HttpPatch("{id}/contact")]
        public async Task<IActionResult> UpdateContact(int id, [FromBody] UpdateStudentCommand command)
        {
            if (id != command.Id)
                return BadRequest("El id no coincide");

            return Ok(await Mediator.Send(command));
        }
    }
}
