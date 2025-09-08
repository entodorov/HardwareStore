using BusinessLayer;
using BusinessLayer.Products;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.ProductContext
{
    public class RAMContext : IDB<RAM,int>
    {
        private readonly HardwareDBContext dbContext;

        public RAMContext(HardwareDBContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task CreateAsync(RAM item)
        {
            try
            {
                dbContext.RAMs.Add(item);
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
                RAM ramFromDb = await ReadAsync(key);

                if (ramFromDb != null)
                {
                    dbContext.RAMs.Remove(ramFromDb);
                    await dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new ArgumentException("RAM with that id does not exist!");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ICollection<RAM>> ReadAllAsync(bool useNavigationalProperties = false)
        {
            try
            {
                IQueryable<RAM> query = dbContext.RAMs;

                if (useNavigationalProperties)
                {
                    query = query.Include(r => r.Orders)
                                 .Include(r => r.Images);
                }

                return await query.ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<RAM> ReadAsync(int key, bool useNavigationalProperties = false)
        {
            try
            {
                IQueryable<RAM> query = dbContext.RAMs;

                if (useNavigationalProperties)
                {
                    query = query.Include(r => r.Orders)
                                 .Include(r => r.Images);
                }

                return await query.FirstOrDefaultAsync(r => r.Id == key);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task UpdateAsync(RAM item, bool useNavigationalProperties = false)
        {
            try
            {
                RAM ramFromDb = await ReadAsync(item.Id, useNavigationalProperties);

                if (ramFromDb != null)
                {
                    ramFromDb.Brand = item.Brand;
                    ramFromDb.Model = item.Model;
                    ramFromDb.Price = item.Price;
                    ramFromDb.Description = item.Description;
                    ramFromDb.Icon_img = item.Icon_img;
                    ramFromDb.Size = item.Size;
                    ramFromDb.Speed = item.Speed;
                    ramFromDb.RAMType = item.RAMType;

                    if (useNavigationalProperties)
                    {
                        var originalOrders = ramFromDb.Orders.ToList();
                        var newOrders = item.Orders.ToList();


                        for (var i = 0; i < newOrders.Count; i++)
                        {
                            Order orderFromDb = await dbContext.Orders.FindAsync(newOrders[i].Id);
                            if (orderFromDb != null)
                            {
                                newOrders[i] = orderFromDb;
                            }
                        }
                        ramFromDb.Orders = newOrders;


                        var newImages = item.Images.ToList();
                        for (var i = 0; i < newImages.Count; i++)
                        {
                            Image image = dbContext.Images.FirstOrDefault(x => x.Id == newImages[i].Id);
                            if (image != null)
                            {
                                newImages[i] = image;
                            }

                        }
                        ramFromDb.Images = newImages;
                    }

                    await dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new ArgumentException("RAM with that id does not exist!");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
