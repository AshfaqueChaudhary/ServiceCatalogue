using System.ComponentModel.DataAnnotations;

namespace ServiceCatalogue.Business.Dtos.UserDtos
{
    public class UserSearchCriteriaDto
    {
        public string? UserName { get; set; }
        public string? EmployeeName { get; set; }
        public int? TypeID { get; set; }
        public bool? Valid { get; set; }
        public bool? UseActiveDirectoryAuth { get; set; }
        public bool? CanAccessDev { get; set; }
        public bool? CanAccessProd { get; set; }
        public DateTime? CreatedDateFrom { get; set; }
        public DateTime? CreatedDateTo { get; set; }
        public int? MinTokenExpiry { get; set; }
        public int? MaxTokenExpiry { get; set; }
    }
}