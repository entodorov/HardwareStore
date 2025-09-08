using BusinessLayer.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class Order
    {
        [Key]
        [Required]
        public int Id { get; set; }
        
        
        [Required]
        public Product Product { get; set; }
        [Required]
        public int Quantity { get; set; }
        [Required]
        [Range(0,999999)]
        [Precision(18, 2)]
        public decimal Price { get; set; }

        [Required]
        [Range(0, 999999)]
        [Precision(18, 2)]
        public decimal ProductPrice { get; set; }

        public OrderStatus Status { get; set; }
        [Required]
        public bool IsSelected { get; set; }
        
        public Transaction? Transaction { get; set; }

        public User User;

        public Order    ()
        {
            
        }



        public Order( Product product, int quantity, decimal price, OrderStatus status, User user)
        {
            this.Product= product;
            this.Quantity= quantity;
            this.Price= price;
            this.ProductPrice = product.Price;
            this.Status= status;
            this.User= user;
            IsSelected= true;

            

        }
















    }
}
