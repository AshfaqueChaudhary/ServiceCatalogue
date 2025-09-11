using ServiceCatalogue.Business.Dtos.ApplicationDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCatalogue.Business.Dtos.DomainDtos
{
   public class DomainReadDto
    {
    
        public int Id { get; set; }
        public string DomainName { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public int ServerId { get; set; }
        public string ServerName { get; set; }
        public string ApplicationName { get; set; }
        public int ApplicationId { get; set; }
    }
}



