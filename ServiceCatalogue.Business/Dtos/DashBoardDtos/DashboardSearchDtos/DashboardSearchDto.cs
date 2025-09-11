namespace ServiceCatalogue.Business.Dtos.DashBoardDtos
{
    public class DashboardSearchDto
    {
        // للسيرفرات
        public string? ServerName { get; set; }
        public string? ServerIP { get; set; } // من TblServer

        // للدومينات
        public string? DomainName { get; set; }

        // للتطبيقات
        public string? ApplicationName { get; set; } // AppName في TblApplication
        public int? ApplicationTypeId { get; set; } // AppType في TblApplication

        // للحسابات
        public string? AccountName { get; set; } // Name في TtblAccount

        // لأصحاب السيرفرات
        public string? ServerOwnerName { get; set; } // افترضنا وجود ServerOwnerName في TblServerOwner

        // لأنواع التطبيقات
        public string? ApplicationTypeName { get; set; } // افترضنا AppTypeName في TblApplicationType

        // لإصدارات نظام التشغيل
        public string? ServerOsVersion { get; set; } // افترضنا VersionName في TblServerOSVersion

        // لمناطق السيرفرات
        public string? ServerZoneName { get; set; } // افترضنا ZoneName في TblServerZone

        // لقواعد البيانات
        public string? DatabaseName { get; set; } // افترضنا DbName في TblDatabase

        // لبيئات السيرفرات
        public string? ServerEnvName { get; set; } // افترضنا EnvName في TblServerEnv

        // لأنواع السيرفرات
        public string? ServerTypeName { get; set; } // افترضنا TypeName في TblServerType

        // حقل عام للبحث في الـ Description (موجود في معظم الكيانات)
        public string? Description { get; set; }
    }
}