namespace CapacitacionApi.Errors
{
    public class BusinessRuleException(int statusCode, string message) : Exception(message)
    {
        public int StatusCode { get; } = statusCode;
    }
}
