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
    public class Storage : Product
    {
        
        [Required]
        [Range(1, 10000)]
        public int Capacity { get; set; } 

        [Required]
        public StorageType StorageType { get; set; }

        [Required]
        public InterfaceType Interface { get; set; }

        [Range(1, 7000)] 
        public int ReadSpeed { get; set; } // in MB/s

        [Range(1, 7000)] 
        public int WriteSpeed { get; set; } // in MB/s

        

        public Storage()
        {
            Orders = new List<Order>();
            Images = new List<Image>();
        }

        public Storage(int capacity, StorageType type, InterfaceType interfaceType, int readSpeed, int writeSpeed, string brand, string model, decimal price, byte[] icon_img, string description = "")
        {
            this.Type = ProductType.Storage;
            Capacity = capacity;
            StorageType = type;
            Interface = interfaceType;
            ReadSpeed = readSpeed;
            WriteSpeed = writeSpeed;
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
