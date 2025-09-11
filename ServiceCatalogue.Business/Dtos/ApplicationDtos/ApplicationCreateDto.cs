namespace ServiceCatalogue.Business.Dtos.ApplicationDtos
{
    public class ApplicationCreateDto
    {
        public string AppName { get; set; } = null!;
        public string AppUrl { get; set; } = null!;
        public string AppPort { get; set; } = null;
        public string AppPool { get; set; } = null;
        public string? AppDesc { get; set; }
        public int AppType { get; set; }
        public bool IsServiceOnline { get; set; } = false;
        public int? ServerId { get; set; }
        public bool IsActive { get; set; }
        public string? AppPhysicalPath { get; set; }
        public int CreatedBy { get; set; }


    }
}
