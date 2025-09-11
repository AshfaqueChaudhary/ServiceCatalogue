namespace ServiceCatalogue.Business.Dtos.DatabaseDtos
{
    public class TblDatabaseSearchCriteriaDto
    {
        public string DbName { get; set; } // اختياري
        public string DbDesc { get; set; } // اختياري
        public int? DbTypeId { get; set; } // اختياري
        public int? ServerId { get; set; } // اختياري
        public bool? IsActive { get; set; } // اختياري
        public bool? DbNeedToMoveToRac { get; set; } // اختياري
        public bool? DbMovedToRac { get; set; } // اختياري
    }
}