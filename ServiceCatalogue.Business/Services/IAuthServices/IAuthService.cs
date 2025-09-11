using ServiceCatalogue.Api.Models;
using ServiceCatalogue.Business.Dtos.LoginDtos;
using ServiceCatalogue.DataAccess.Models.Auths;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceCatalogue.Business.Services.IAuthServices
{
    public interface IAuthService
    {
        Task<AuthModel> LoginAsync(LoginDto model);

    }
}
