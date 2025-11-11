using Domain.Exceptions;
using Shared.ErrorModeling;

namespace E_Commerce.API.CustemExceptionMiddelware
{
    public class CustemExceptionHandelerMiddelware
    {
        private readonly RequestDelegate next;
        private readonly ILogger<CustemExceptionHandelerMiddelware> logger;

        public CustemExceptionHandelerMiddelware(RequestDelegate next, ILogger<CustemExceptionHandelerMiddelware> logger)
        {
            this.next = next;
            this.logger = logger;
        }
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await next.Invoke(httpContext);
                if (httpContext.Response.StatusCode == StatusCodes.Status404NotFound)
                {
                    var res = new ErrorToReturn()
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        ErrorMessage = $"the endpoint {httpContext.Request.Path} is not found"
                    };
                    await httpContext.Response.WriteAsJsonAsync(res);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "something went wrong");
                var responce = new ErrorToReturn()
                {
                    ErrorMessage = ex.Message
                };
                httpContext.Response.StatusCode = ex switch
                {
                    NotFoundException => StatusCodes.Status404NotFound,
                    UnauthorisedException => StatusCodes.Status404NotFound,
                    BadRequestException badRequestException => GetBadRequestErrors(badRequestException, responce),
                    _ => StatusCodes.Status500InternalServerError
                };
                httpContext.Response.ContentType = "application/json";

                await httpContext.Response.WriteAsJsonAsync(responce);
            }
        }

        private int GetBadRequestErrors(BadRequestException badRequestException, ErrorToReturn responce)
        {
            responce.Errors = badRequestException.Errors;
            return StatusCodes.Status400BadRequest;
        }
    }
}
