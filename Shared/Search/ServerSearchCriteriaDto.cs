namespace ServiceCatalogue.Shared.Search
{
    public class ServerSearchCriteriaDto
    {
        public string? ServerName { get; set; } // اختياري
        public string? ServerIP { get; set; } // اختياري
        public int? ServerType { get; set; } // nullable عشان يكون اختياري
        public int? Owner { get; set; } // nullable عشان يكون اختياري
        public int? ServerOS { get; set; } // nullable عشان يكون اختياري
        public int? OSVersion { get; set; } // nullable عشان يكون اختياري
        public int? ServerEnv { get; set; } // nullable عشان يكون اختياري
        public string? Description { get; set; } // اختياري
        public bool? IsActive { get; set; } // nullable عشان يكون اختياري

        //ServerName,ServerIP,IsActive,Description using
        public int? ServerOSId { get; set; }
        public int? ServerOSVerId { get; set; }
        public int? ServerEnvId { get; set; }
        public int? ServerTypeId { get; set; }
        public int? ServerOwnerId { get; set; }
        public int? ServerZoneId { get; set; }
        public string? OSName { get; set; }
        public string? OwnerName { get; set; }
        public string? EnvName { get; set; }
        public string? TypeName { get; set; }
    }
}