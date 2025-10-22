using ShopSphere.Business.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopSphere.Business.Interfaces
{
    public interface IRegisterService
    {
        Task<string> Register(RegisterDTO registerDTO);
    }
}
