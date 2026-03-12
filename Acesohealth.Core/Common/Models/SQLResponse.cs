namespace Acesohealth.Core.Common.Models
{
    public class SQLResponse
    {
        public int StatusCode { get; set; }
        public string? Message { get; set; }
        public int Status { get; set; }
        public string? ErrorDetail { get; set; }
        public int FailedRecords { get; set; }
        public int SuccessRecords { get; set; }
        public object? Data { get; set; }

    }
}
