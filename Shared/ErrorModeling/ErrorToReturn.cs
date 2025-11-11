namespace Shared.ErrorModeling
{
    public class ErrorToReturn
    {
        public int StatusCode { get; set; }
        public string ErrorMessage { get; set; }
        public List<string> Errors { get; set; } = new();
    }

}

