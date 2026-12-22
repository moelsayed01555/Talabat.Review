namespace Talabat2.apis.Errors
{
    
        public class ApiValidationErrorResponse : ApiErrorResponse
        {
            public IEnumerable<string> Errors { get; set; } = new List<string>();

            public ApiValidationErrorResponse() : base(400)
            {
            }
        }
    
}
