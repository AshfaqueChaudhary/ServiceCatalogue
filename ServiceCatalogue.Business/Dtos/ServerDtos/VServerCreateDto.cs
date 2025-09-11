using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCatalogue.Business.Dtos.ServerDtos
{
  public  class VServerCreateDto
    {
        public string ServerName { get; set; } = null!;
        public string ServerIP { get; set; } = null!;
        public int ServerOSId { get; set; }  // معرف النظام
        public int ServerOSVerId { get; set; } // معرف إصدار النظام
        public int ServerEnvId { get; set; } // معرف البيئة
        public int ServerTypeId { get; set; } // معرف نوع الخادم
        public int ServerOwnerId { get; set; } // معرف المالك
        public int? ServerZoneId { get; set; } 
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true; // افتراضيًا نشط
    }
}
