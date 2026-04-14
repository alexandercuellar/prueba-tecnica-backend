using Application.Wrappers;
using System.Collections.Generic;
using System.Net;
using System.Text.Json;

namespace WebApi.Milldleware
{
    public class ErrorHandlerMilldleware
    {
        private readonly RequestDelegate _next;

        public ErrorHandlerMilldleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception error)
            {
                var response = context.Response;
                response.ContentType = "application/json";
                var responseMondel = new Response<string> { Succeeded = false, Message =error?.Message };

               switch (error)
                {
                    case Application.Exceptions.ApiException e:
                        response.StatusCode = (int)HttpStatusCode.BadRequest;
                        break;
                    case Application.Exceptions.ValidationException e:
                        response.StatusCode = (int)HttpStatusCode.BadRequest;
                        responseMondel.Errors=e.Erros;
                        break;
                    case KeyNotFoundException e:
                      response.StatusCode=(int)HttpStatusCode.NotFound;
                        break;
                    default:
                        response.StatusCode = (int)HttpStatusCode.InternalServerError;
                        break;
                }
            var result = JsonSerializer.Serialize(responseMondel);

                await  response.WriteAsync(result);
            }

        }
    }
}
