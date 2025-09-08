using BusinessLayer.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BusinessLayer.Products
{
    public class CPU: Product
    {
        
        [Required]
        [Range(1, 5)]
        public double Speed { get; set; }
        [Required]
        [Range(1, 20)]
        public int Cores { get; set; }
        [Required]
        [Range(1, 40)]
        public int Threats { get; set; }
        [Required]
        [Range(1, 7)]
        public double BoostSpeed { get; set; }
        [Required]
        public SocketType SocketType { get; set; }


        public CPU()
        {
            Orders = new List<Order>();
            Images = new List<Image>();
        }

        public CPU(double speed,double boostSpeed, int cores, int threats, string brand, string model, decimal price, byte[] icon_img,SocketType socketType, string description = "")
        {
            this.Type = ProductType.CPU;
            Speed = speed;
            Cores = cores;
            Threats = threats;
            Brand = brand;
            Model = model;
            Price = price;
            BoostSpeed = boostSpeed;
            SocketType = socketType;
            Description = description;

            Icon_img = icon_img;
            Orders = new List<Order>();
            Images = new List<Image>();
        }
    }
}
