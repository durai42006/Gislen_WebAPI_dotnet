using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ShopSphere.Business.DTO
{
    public class CartProductDTO
    {
        [Required(ErrorMessage ="ProductId is required")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        //[Range(1,int.MaxValue, ErrorMessage ="Minimum 1 required")]
        public int Quantity { get; set; }
    }
}
