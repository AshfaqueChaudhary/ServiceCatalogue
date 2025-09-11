namespace ServiceCatalogue.Business.Dtos.DBObjectTypeDtos
{
    public class DBObjectTypeReadDto
    {
        public int Id { get; set; }
        public string ObjectTypeName { get; set; } = null!;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? LastUpdatedUser { get; set; }
        public DateTime? LastUpdatedDate { get; set; }
    }
}
