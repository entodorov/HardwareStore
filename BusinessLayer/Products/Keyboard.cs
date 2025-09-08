using BusinessLayer.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static NuGet.Packaging.PackagingConstants;

namespace BusinessLayer.Products
{
    public class Keyboard : Product
    {
        [Required]
        public KeyboardType KeyboardType { get; set; } 
        [Required]
        public string SwitchType {  get; set; }


        public Keyboard()
        {
            Orders = new List<Order>();
            Images = new List<Image>();
        }

        public Keyboard(KeyboardType keyboardtype, string switchtype, string brand, string model, decimal price, byte[] icon_img, string description = "")
        {
            this.Type = ProductType.Keyboard;
            KeyboardType = keyboardtype;
            SwitchType = switchtype;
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
