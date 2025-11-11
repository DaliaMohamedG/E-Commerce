using Microsoft.AspNetCore.Mvc;
using Shared.ErrorModeling;

namespace E_Commerce.API.Factorings
{
    public static class ApiResponceFactory
    {
        public static IActionResult GenerateValidationErrorResponse(ActionContext context)
        {
            var errors = context.ModelState.Where(m => m.Value.Errors.Any())
                       .Select(m => new ValidationErrors()
                       {
                           Filed = m.Key,
                           Errors = m.Value.Errors.Select(e => e.ErrorMessage)
                       });
            var rspn = new ValidationErrorToReturn()
            {
                validationErrors = errors
            };
            return new BadRequestObjectResult(rspn);
        }
    }
}
