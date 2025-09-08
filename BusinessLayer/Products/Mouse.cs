using BusinessLayer.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Products
{
    public class Mouse : Product
    {
        [Required]
        [Range(1, 20)]
        public int Buttons { get; set; }  

        

        [Required]
        [Range(100, 16000)]
        public int DPI { get; set; }  

        

        public Mouse()
        {
            Orders = new List<Order>();
            Images = new List<Image>();
        }

        public Mouse(int buttons, int dpi, string brand, string model, decimal price, byte[] icon_img, string description = "")
        {
            this.Type = ProductType.Mouse;
            
            Buttons = buttons;
            
            DPI = dpi;
            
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
