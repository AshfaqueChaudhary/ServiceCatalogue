namespace ServiceCatalogue.Business.Dtos.ApplicationDtos
{
    public class ApplicationReadDto
    {
        public int Id { get; set; }
        public string AppName { get; set; }
        public string AppUrl { get; set; }
        public bool IsServiceOnline { get; set; }
        public bool IsActive { get; set; }
        public string AppDesc { get; set; }
        public string AppPhysicalPath { get; set; }
        public string AppPool { get; set; }
        public string AppPort { get; set; } // غيرناه من int? لـ string
        public int? AppTypeId { get; set; }
        public string ApplicationTypeName { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? LastUpdatedBy { get; set; }
        public int? ServerId { get; set; }
        public string ServerName { get; set; }
        public DateTime? LastUpdatedDate { get; set; }
    }
}