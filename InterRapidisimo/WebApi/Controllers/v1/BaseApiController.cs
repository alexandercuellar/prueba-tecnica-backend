using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers.v1
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    public abstract class BaseApiController : ControllerBase
    {

        //controlador que sirve para usar la inversión de dependencias de mediator
        private IMediator _mediator;
        protected  IMediator Mediator =>_mediator ??= HttpContext.RequestServices.GetService<IMediator>();
    }
}
