namespace ServiceCatalogue.DataAccess.Models.ResultDtos
{
    public class Results
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        
        public Results(bool success, string message)
        {
            IsSuccess = success;
            Message = message;
        }
        
        public static Results Ok(string message = "Operation completed successfully.") => new Results(true, message);
        public static Results Fail(string message) => new Results(false, message);
    }
}
