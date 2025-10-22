using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoApp_V2.API;

namespace ToDoApp_V2.DataAccess.Interfaces
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<IEnumerable<User>> GetMaleUsers();
        Task<IEnumerable<User>> GetFemaleUsers();
    }
}
