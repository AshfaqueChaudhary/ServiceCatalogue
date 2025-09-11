using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCatalogue.Business.Dtos.ApplicationDtos
{
    public class ApplicationUpdateDto
    {
        public int Id { get; set; }
        public string AppName { get; set; } = null!;
        public string AppUrl { get; set; } = null!;
        public string AppPort { get; set; } = null!;
        public string AppPool { get; set; } = null!;
        public string? AppDesc { get; set; }
        public bool IsActive { get; set; }

        public int AppType { get; set; }
        public bool IsServiceOnline { get; set; } = false;
        public int? ServerId { get; set; }
        public string? AppPhysicalPath { get; set; }
        public DateTime LastUpdatedDateTime { get; set; } = DateTime.Now;
    }
}

