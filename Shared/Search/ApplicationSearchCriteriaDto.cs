namespace ServiceCatalogue.Shared.Search
{
    public class ApplicationSearchCriteriaDto
    {
        public string AppName { get; set; } // اختياري
        public string AppUrl { get; set; } // اختياري
        public int? AppPort { get; set; } // اختياري
        public string AppPool { get; set; } // اختياري
        public string AppDesc { get; set; } // اختياري
        public int? AppType { get; set; } // اختياري
        public bool? IsServiceOnline { get; set; } // اختياري
        public int? ServerId { get; set; } // اختياري
        public string AppPhysicalPath { get; set; } // اختياري
        public bool? IsActive { get; set; } // اختياري
    }
}