namespace Shared.ErrorModeling
{
    public class ValidationErrors
    {
        public string Filed { get; set; } = null!;
        public IEnumerable<string> Errors { get; set; } = [];
    }
}
