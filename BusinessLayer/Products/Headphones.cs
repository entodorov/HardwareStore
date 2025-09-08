using BusinessLayer.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Products
{
    public class Headphones : Product
    {
        [Required]
        public string HeadphonesType { get; set; }  // Type of headphones, e.g., Over-Ear, In-Ear, On-Ear

        [Required]
        [Range(1, 10)]
        public int CableLength { get; set; }  

        [Required]
        [Range(1, 100)]
        public int MaxDB { get; set; }  

        

        public Headphones()
        {
            Orders = new List<Order>();
            Images = new List<Image>();
        }

        public Headphones(string headphonestype, int cableLength, int MaxDB, string brand, string model, decimal price, byte[] icon_img, string description = "")
        {
            this.Type = ProductType.Headphones;
            HeadphonesType = headphonestype;
            CableLength = cableLength;
            this.MaxDB = MaxDB;
            
            Brand = brand;
            Model = model;
            Price = price;

            Icon_img = icon_img;
            Description = description;
            Orders = new List<Order>();
            Images = new List<Image>();
        }
    }
}
