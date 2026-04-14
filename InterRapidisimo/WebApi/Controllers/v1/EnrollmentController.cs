using Application.Features.Enrollment.Commands.DeleteEnrollStudentCommand;
using Application.Features.Enrollment.Commands.EnrollStudentCommand;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class EnrollmentController : BaseApiController
    {
        [HttpPost("Matricula")]
       public async Task<IActionResult> Enroll([FromBody] EnrollStudentCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete("Eliminar")]
        public async Task<IActionResult> DeleteEnroll([FromQuery] int studentId, [FromQuery] int subjectId)
        {
            return Ok(await Mediator.Send(new DeleteEnrollStudentCommand
            {
                StudentId = studentId,
                SubjectId = subjectId
            }));
        }
    }
}
