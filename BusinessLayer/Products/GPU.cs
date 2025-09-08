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
    public class GPU : Product
    {
        
        [Required]
        [Range(1, 3)]
        public double CoreClockSpeed { get; set; }

        

        [Required]
        [Range(1, 24)]
        public int MemorySize { get; set; }

        [Required]
        [MaxLength(50, ErrorMessage = "Too long memory type")]
        public GPUMemoryType MemoryType { get; set; } 

        

        public GPU()
        {
            Orders = new List<Order>();
            Images = new List<Image>();
        }

        public GPU(double coreClockSpeed, string brand, string model, int memorySize, GPUMemoryType memoryType, decimal price, byte[] icon_img, string description = "")
        {
            this.Type = ProductType.GPU;    
            CoreClockSpeed = coreClockSpeed;
            Brand = brand;
            Model = model;
            MemorySize = memorySize;
            MemoryType = memoryType;
            Price = price;
            Description = description;

            Icon_img = icon_img;
            Orders = new List<Order>();
            Images = new List<Image>();
        }
    }
}
