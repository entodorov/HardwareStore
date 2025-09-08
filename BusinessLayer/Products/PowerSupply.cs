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
    public class PowerSupply : Product
    {
        
        [Required]
        [Range(100, 2000)] 
        public int Power { get; set; }

        [Required]
        [MaxLength(50, ErrorMessage = "Efficiency rating is too long")]
        public PSUEfficiencyRating EfficiencyRating { get; set; } 

        [Required]
        [MaxLength(50, ErrorMessage = "Form factor is too long")]
        public PSUFormFactor FormFactor { get; set; } 

        

        

        public PowerSupply()
        {
            Orders = new List<Order>();
            Images = new List<Image>();
        }

        public PowerSupply(int power, PSUEfficiencyRating efficiencyRating, PSUFormFactor formFactor, string brand, string model, decimal price, byte[] icon_img, string description = "")
        {
            this.Type = ProductType.PowerSupply;
            Power = power;
            EfficiencyRating = efficiencyRating;
            FormFactor = formFactor;
           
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
