using Application.Exceptions;
using Application.Interfaces;
using Application.Wrappers;
using Microsoft.AspNetCore.Mvc.Controllers;
using System.Net;
using System.Text.Json;

namespace MakersLoans.Middelwares
{
    public class ErrorHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ICurrentUserService _currentUser;

        public ErrorHandlerMiddleware(RequestDelegate next, ICurrentUserService currentUser)
        {
            _next = next;
            _currentUser = currentUser;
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
                var responseModel = new Response<string>() { Succeeded = false, Message = error.Message };

                var user = _currentUser.Id;

                string ipAddress = _currentUser.GetIpAddress();

                var controller = context.GetEndpoint()?
                    .Metadata
                    .GetMetadata<ControllerActionDescriptor>()?
                    .ControllerName
                    ?? "Unknown Controller";

                var action = context.GetEndpoint()?
                    .Metadata
                    .GetMetadata<ControllerActionDescriptor>()?
                    .ActionName
                    ?? "Unknown Action";

                var method = context.Request.Method
                    ?? "Unknown Method";

                switch (error)
                {
                    case ApiException e:
                        // Custom application error
                        response.StatusCode = (int)HttpStatusCode.BadRequest;

                        break;
                    case AuthenticationException e:
                        // Custom application error
                        response.StatusCode = (int)HttpStatusCode.Unauthorized;
                        responseModel.Errors = e.Errors;

                        break;
                    case AuthorizationException e:
                        // Custom application error
                        response.StatusCode = (int)HttpStatusCode.Unauthorized;
                        responseModel.Errors = e.Errors;

                        break;
                    case ValidationException e:
                        // Custom application error
                        response.StatusCode = (int)HttpStatusCode.BadRequest;
                        responseModel.Errors = e.Errors;

                        break;
                    case KeyNotFoundException e:
                        // Not found error
                        response.StatusCode = (int)HttpStatusCode.NotFound;

                        break;
                    default:
                        // Unhandled error
                        response.StatusCode = (int)HttpStatusCode.InternalServerError;

                        break;
                }

                var result = JsonSerializer.Serialize(responseModel);

                Console.WriteLine(error.ToString());

                await response.WriteAsync(result);
            }
        }
    }
}
