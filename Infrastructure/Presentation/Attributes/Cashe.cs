using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Services.Abstructions.Contracts;

namespace Presentation.Attributes
{
    public class Cashe(int DurationInSEC = 90) : ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            string Cashecode = CreateCasheKey(context.HttpContext.Request);
            ICasheService casheService = context.HttpContext.RequestServices.GetRequiredService<ICasheService>();
            var cval = await casheService.GetAsync(Cashecode);
            if (cval is not null)
            {
                context.Result = new ContentResult()
                {
                    Content = cval,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
            }
            var Excontext = await next.Invoke();
            if (Excontext.Result is OkObjectResult res)
            {
                await casheService.SetAsync(Cashecode, (string)res.Value, TimeSpan.FromSeconds(DurationInSEC));
            }
        }

        private string CreateCasheKey(HttpRequest request)
        {
            StringBuilder key = new StringBuilder();
            key.Append(request.Path + '?');
            foreach (var item in request.Query.OrderBy(q => q.Key))
            {
                key.Append($"{item.Key}={item.Value}&");
            }
            return key.ToString();
        }
    }
}
