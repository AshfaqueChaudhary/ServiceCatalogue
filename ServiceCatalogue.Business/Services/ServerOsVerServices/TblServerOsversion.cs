using ServiceCatalogue.Api.Models;

namespace ServiceCatalogue.Business.Services.ServerOsVerServices
{
    public class TblServerOsversion : TblServerOSVersion
    {
        public string ServerOsverName { get; set; }
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}