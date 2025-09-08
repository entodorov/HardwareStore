using BusinessLayer;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer;
using BusinessLayer.Enums;

namespace DataLayer
{
    public class OrderContext : IDB<Order, int>
    {
        private readonly HardwareDBContext dbContext;

        public OrderContext(HardwareDBContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task CreateAsync(Order item)
        {
            try
            {
                dbContext.Orders.Add(item);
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
                Order orderFromDb = await ReadAsync(key);

                if (orderFromDb != null)
                {
                    dbContext.Orders.Remove(orderFromDb);
                    await dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new ArgumentException("Order with that id does not exist!");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ICollection<Order>> ReadAllAsync(bool useNavigationalProperties = false)
        {
            try
            {
                IQueryable<Order> query = dbContext.Orders;

                
                if (useNavigationalProperties)
                {
                    query = query.Include(o => o.Product)
                                 .Include(o => o.Transaction);
                }

                
                

                return await query.ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Order> ReadAsync(int key, bool useNavigationalProperties = false)
        {
            try
            {
                IQueryable<Order> query = dbContext.Orders;

                
                if (useNavigationalProperties)
                {
                    query = query.Include(o => o.Product)
                                 .Include(o => o.Transaction);
                }

                
                return await query.FirstOrDefaultAsync(o => o.Id == key);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task UpdateAsync(Order item, bool useNavigationalProperties = false)
        {
            try
            {
                Order orderFromDb = await ReadAsync(item.Id, useNavigationalProperties);

                
                orderFromDb.Quantity = item.Quantity;
                orderFromDb.Price = item.Price;
                orderFromDb.Status = item.Status;
                orderFromDb.IsSelected = item.IsSelected;

                
                if (useNavigationalProperties)
                {
                    Product productDB = null;

                    switch(item.Product.Type)
                    {
                        case ProductType.Case:
                            productDB = await dbContext.Cases.FindAsync(item.Product.Id);
                            break;
                        case ProductType.CPU:
                            productDB = await dbContext.CPUs.FindAsync(item.Product.Id);
                            break;
                        case ProductType.GPU:
                            productDB = await dbContext.GPUs.FindAsync(item.Product.Id);
                            break;
                        case ProductType.Motherboard:
                            productDB = await dbContext.Motherboards.FindAsync(item.Product.Id);
                            break;
                        case ProductType.PowerSupply:
                            productDB = await dbContext.PowerSupplies.FindAsync(item.Product.Id);
                            break;
                        case ProductType.RAM:
                            productDB = await dbContext.RAMs.FindAsync(item.Product.Id);
                            break;
                        case ProductType.Storage:
                            productDB = await dbContext.Storages.FindAsync(item.Product.Id);
                            break;
                    }
                    
                    if(productDB!= null)
                    {
                        orderFromDb.Product = productDB;
                    }
                    else
                    {
                        orderFromDb.Product = item.Product;
                    }
                    if (item.Transaction != null)
                    {
                        Transaction bill = await dbContext.Bills.FindAsync(item.Transaction.Id);
                        if (bill != null)
                        {
                            orderFromDb.Transaction = bill;
                        }
                        else
                        {
                            orderFromDb.Transaction = item.Transaction;
                        }
                        
                    }

                    else
                    {
                        orderFromDb.Transaction = null;
                    }
                }

                await dbContext.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }

}
