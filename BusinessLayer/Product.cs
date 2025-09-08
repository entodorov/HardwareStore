using BusinessLayer.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public ProductType Type { get; set; }

        [Required]
        [MaxLength(100, ErrorMessage = "Too long brand name")]
        public string Brand { get; set; }

        [Required]
        [MaxLength(100, ErrorMessage = "Too long model name")]
        public string Model { get; set; }

        [Required]
        [Range(0.01, 5000)]
        [Precision(18, 2)]
        public decimal Price { get; set; }

        [MaxLength(5000, ErrorMessage = "Too long description")]
        public string? Description { get; set; }

        public List<Order> Orders { get; set; }

        [Required]
        public byte[] Icon_img { get; set; }

        public List<Image> Images { get; set; }

        public Product()
        {
            Orders = new List<Order>();
            Images = new List<Image>();
        }

    }
}
