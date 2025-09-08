using BusinessLayer;
using BusinessLayer.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class CartContext : IDB<Cart, int>
    {
        private readonly HardwareDBContext dbContext;

        public CartContext(HardwareDBContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task CreateAsync(Cart item)
        {
            try
            {
                dbContext.Carts.Add(item); 
                await dbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task DeleteAsync(int key)
        {
            try
            {
                Cart cartFromDb = await ReadAsync(key);

                if (cartFromDb != null)
                {
                    dbContext.Carts.Remove(cartFromDb);
                    await dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new ArgumentException("Cart with that id does not exist!");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ICollection<Cart>> ReadAllAsync(bool useNavigationalProperties = false)
        {
            try
            {
                IQueryable<Cart> query = dbContext.Carts;

                if (useNavigationalProperties)
                {
                    
                    query = query.Include(c => c.Orders).ThenInclude(x => x.Product);
                }

                return await query.ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Cart> ReadAsync(int key, bool useNavigationalProperties = false)
        {
            try
            {
                IQueryable<Cart> query = dbContext.Carts;

                if (useNavigationalProperties)
                {
                    query = query.Include(c=>c.Orders).ThenInclude(x => x.Product);
                }

                return await query.FirstOrDefaultAsync(c => c.Id == key);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task UpdateAsync(Cart item, bool useNavigationalProperties = false)
        {
            try
            {
                Cart cartFromDb = await ReadAsync(item.Id);


                cartFromDb.Price = item.Price;
                if (useNavigationalProperties && item.Orders != null)
                {
                    List<Order> orders = item.Orders.ToList();

                    for (var i = 0;i< orders.Count;i++)
                    {

                        Order existingOrder = await dbContext.Orders.FirstOrDefaultAsync(x=>x.Id==orders[i].Id);
                        if (existingOrder != null)
                        {
                            cartFromDb.Orders.Add(existingOrder);
                        }
                        else
                        {
                            cartFromDb.Orders.Add(orders[i]);
                        }
                    }
                }

                await dbContext.SaveChangesAsync();

            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task UpdateCartPrice(int id)
        {
            Cart cart = await ReadAsync(id,true);
            List<Order> orders = cart.Orders.Where(x=>x.IsSelected == true).ToList();
            cart.Price = CalculatePriceOfOrders(orders);
            await dbContext.SaveChangesAsync();

        }

        public decimal CalculatePriceOfOrders(ICollection<Order> orders)
        {
            decimal total = 0;
            if(orders != null && orders.Count>0)
            {
                foreach (Order order in orders)
                {
                    total += order.Price;
                }
            }
            return total;
        }



        public async Task SelectAll(int id)
        {
            Cart cart = await ReadAsync(id,true);
            for(var i = 0; i < cart.Orders.Count; i++)
            {
                var order = cart.Orders[i];
                order.IsSelected = true;
            }  
            await dbContext.SaveChangesAsync();
        }

        public async Task DeleteSelected(int id)
        {
            Cart cart = await ReadAsync(id, true);
            for (var i = 0; i < cart.Orders.Count; i++)
            {
                var order = cart.Orders[i];
                if(order.IsSelected)
                {
                    dbContext.Orders.Remove(order);
                }
            }
            cart.Price = 0;
            await dbContext.SaveChangesAsync();
        }
    }
}
