using BusinessLayer.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Products
{
    public class RAM : Product
    {
        
        [Required]
        [Range(1, 128)] 
        public int Size { get; set; }

        [Required]
        [Range(1000, 5000)] 
        public int Speed { get; set; }

        [Required]
        [MaxLength(50, ErrorMessage = "Too long type")]
        public RAMType RAMType { get; set; } 

        

        public RAM()
        {
            Orders = new List<Order>();
            Images = new List<Image>();
        }

        public RAM(int size, int speed, RAMType type, string brand, string model, decimal price, byte[] icon_img, string description = "")
        {
            this.Type = ProductType.RAM;
            Size = size;
            Speed = speed;
            RAMType = type;
            Brand = brand;
            Model = model;
            Price = price;
            Description = description;

            Icon_img = icon_img;
            Orders = new List<Order>();
            Images = new List<Image>();
        }
    }
}
