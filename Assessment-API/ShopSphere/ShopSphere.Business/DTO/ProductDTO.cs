using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopSphere.Business.DTO
{
    public class ProductDTO
    {
        [Required(ErrorMessage ="Product name must required")]
        public string? ProductName { get; set; }

        [Required(ErrorMessage = "Product Description must required")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Product price must required")]
        public decimal? ProductPrice { get; set; }

        [Required(ErrorMessage = "Stock is required")]
        public int? Stock { get; set; }
    }
}
