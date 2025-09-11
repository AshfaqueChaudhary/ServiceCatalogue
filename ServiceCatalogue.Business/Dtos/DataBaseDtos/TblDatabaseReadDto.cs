namespace ServiceCatalogue.Business.Dtos.DataBaseDtos
{
    public class TblDatabaseReadDto
    {
        public int Id { get; set; }

        public string DbName { get; set; }
        public string ServerName { get; set; }

        public string DbDesc { get; set; }

        public int ServerId { get; set; }

        public int? DbTypeId { get; set; }

        public bool IsActive { get; set; }

        public bool DbNeedToMoveToRac { get; set; }

        public bool DbMovedToRac { get; set; }

        public int CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }

        public string LastUpdatedBy { get; set; }

        public DateTime? LastUpdatedDate { get; set; }
    }
}
