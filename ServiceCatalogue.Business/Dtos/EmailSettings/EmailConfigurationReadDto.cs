using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCatalogue.Business.Dtos.EmailSettings
{
    public class EmailConfigurationReadDto
    {
        public int Id { get; set; }
        public string? ConfigurationName { get; set; } 
    }
}
