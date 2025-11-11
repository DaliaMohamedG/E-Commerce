using System.Net;

namespace Shared.ErrorModeling
{
    public class ValidationErrorToReturn
    {
        public int StatusCode { get; set; } = (int)HttpStatusCode.BadRequest;
        public string Message { get; set; } = "validation failed";
        public IEnumerable<ValidationErrors> validationErrors { get; set; } = [];
    }
}
