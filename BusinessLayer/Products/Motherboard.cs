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
    public class Motherboard : Product
    {
        
        [Required]
        public FormFactor FormFactor { get; set; }

        [Required]
        [MaxLength(100, ErrorMessage = "Too long socket type")]
        public string SocketType { get; set; } // e.g., LGA1151, AM4

        [Required]
        [MaxLength(100, ErrorMessage = "Too long chipset")]
        public string Chipset { get; set; } // e.g., Z390, X570

        [Required]
        [Range(1, 8)] 
        public int MemorySlots { get; set; }

        [Required]
        [Range(0, 128)] 
        public int MaxMemory { get; set; } // in GB

        [Required]
        [MaxLength(500, ErrorMessage = "Too long expansion slots description")]
        public string ExpansionSlots { get; set; } //PCIe 4.0 x16, PCIe 3.0 x4



        public Motherboard()
        {
            Orders = new List<Order>();
            Images = new List<Image>();
        }

        public Motherboard(FormFactor formFactor, string socketType, string chipset, int memorySlots, int maxMemory, string expansionSlots, string brand, string model, decimal price, byte[] icon_img, string description = "")
        {
            this.Type= ProductType.Motherboard;
            FormFactor = formFactor;
            SocketType = socketType;
            Chipset = chipset;
            MemorySlots = memorySlots;
            MaxMemory = maxMemory;
            ExpansionSlots = expansionSlots;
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
