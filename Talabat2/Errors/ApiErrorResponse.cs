namespace Talabat2.apis.Errors
{
    public class ApiErrorResponse
    {
        public int statusCode { get; set; }

        public string? message { get; set; }

        public ApiErrorResponse(int statusCode, string? message = null)
        {
            this.statusCode = statusCode;
            this.message = message ?? GetDefaultMessageForStatusCode(statusCode);
        }

        private string? GetDefaultMessageForStatusCode(int statusCode)
        {
            return statusCode switch
            {
                400 => "Bad Request",
                401 => "Unauthorized",
                404 => "Resource Not Found",
                500 => "Internal Server Error",
                _ => null
            };
        }
    }
}
