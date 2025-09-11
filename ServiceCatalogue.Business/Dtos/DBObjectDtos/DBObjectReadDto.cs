namespace ServiceCatalogue.Business.Dtos.DBObjectDtos
{
    public class DBObjectReadDto
    {
        public int Id { get; set; }
        public string ObjectName { get; set; } = null!;
        public int ObjectTypeId { get; set; }
        public string? ObjectTypeName { get; set; }
        public string? Schema { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public int DatabaseId { get; set; }
        public string? DatabaseName { get; set; }
        public int? ApplicationId { get; set; }
        public string? ApplicationName { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? LastUpdatedUser { get; set; }
        public DateTime? LastUpdatedDate { get; set; }
    }
}
