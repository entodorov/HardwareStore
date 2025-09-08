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
    public class Case :Product
    {
        
        [Required]
        public FormFactor FormFactor { get; set; } 

        [Required]
        [MaxLength(100, ErrorMessage = "Too long dimensions")]
        public string Dimensions { get; set; } // e.g., "450mm x 200mm x 450mm"

        [Required]
        [Range(1, 10)]
        public string ExpansionSlots { get; set; }

        

        [Required]
        [Range(0, 10)]
        public int IncludedFans { get; set; }

        

        public Case()
        {
            Orders = new List<Order>();
            Images = new List<Image>();
        }

        public Case(FormFactor formFactor, string dimensions, string expansionSlots, int includedFans, string brand, string model, decimal price, byte[] icon_img, string description = "")
        {
            this.Type=ProductType.Case;
            FormFactor = formFactor;
            Dimensions = dimensions;
            ExpansionSlots = expansionSlots;
            
            IncludedFans = includedFans;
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
