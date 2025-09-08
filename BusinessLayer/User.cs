using Azure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class User : IdentityUser
    {

        public Cart Cart { get; set; }
        public List<Order> Orders { get; set; }
        

        public User() {
            Orders = new List<Order>();
        
            Cart = new Cart();

        }

        public User(string username, string email) 
        {
            this.UserName= username;
            this.Email= email;

            
            Orders = new List<Order>();
            Cart = new Cart();
        }

        

        
    }
}
