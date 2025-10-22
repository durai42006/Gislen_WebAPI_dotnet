using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoApp_V2.Business.DTO
{
    public class LoginDTO
    {
        [Required(ErrorMessage ="User ID must required")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Name must be required")]
        public string Name { get; set; }

        [Required(ErrorMessage ="Email must be required")]
        public string Email { get; set; }

    }
}
