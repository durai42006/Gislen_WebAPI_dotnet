using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CheckProject1.Business.DTO
{
    public class LoginDTO
    {
        [Required(ErrorMessage ="UserId required for authentication")]
        public int UserId { get; set; }
    }
}
