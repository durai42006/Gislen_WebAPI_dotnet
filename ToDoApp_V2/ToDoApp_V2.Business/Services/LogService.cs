using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoApp_V2.API;
using ToDoApp_V2.Business.Interfaces;

namespace ToDoApp_V2.Business.Services
{
    public class LogService : ILogService
    {
        public string LogStatement()
        {
            return "This statement is from Log service";
        }
    }
}
