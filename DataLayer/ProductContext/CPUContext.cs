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
    public class CPUContext : IDB<CPU,int>
    {
        private readonly HardwareDBContext dbContext;

        public CPUContext(HardwareDBContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task CreateAsync(CPU item)
        {
            try
            {
                dbContext.CPUs.Add(item);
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
                CPU cpuFromDb = await ReadAsync(key);

                if (cpuFromDb != null)
                {
                    dbContext.CPUs.Remove(cpuFromDb);
                    await dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new ArgumentException("CPU with that id does not exist!");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ICollection<CPU>> ReadAllAsync(bool useNavigationalProperties = false)
        {
            try
            {
                IQueryable<CPU> query = dbContext.CPUs;

                if (useNavigationalProperties)
                {
                    query = query.Include(c => c.Orders)
                                 .Include(c => c.Images);
                }

                return await query.ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<CPU> ReadAsync(int key, bool useNavigationalProperties = false)
        {
            try
            {
                IQueryable<CPU> query = dbContext.CPUs;

                if (useNavigationalProperties)
                {
                    query = query.Include(c => c.Orders)
                                 .Include(c => c.Images);
                }

                return await query.FirstOrDefaultAsync(c => c.Id == key);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task UpdateAsync(CPU item, bool useNavigationalProperties = false)
        {
            try
            {
                CPU cpuFromDb = await ReadAsync(item.Id, useNavigationalProperties);

                if (cpuFromDb != null)
                {
                    cpuFromDb.Brand = item.Brand;
                    cpuFromDb.Model = item.Model;
                    cpuFromDb.Price = item.Price;
                    cpuFromDb.Description = item.Description;
                    cpuFromDb.Icon_img = item.Icon_img;
                    cpuFromDb.Speed = item.Speed;
                    cpuFromDb.Cores = item.Cores;
                    cpuFromDb.Threats = item.Threats;
                    cpuFromDb.SocketType = item.SocketType;
                    cpuFromDb.BoostSpeed = item.BoostSpeed;

                    if (useNavigationalProperties)
                    {
                        var originalOrders = cpuFromDb.Orders.ToList();
                        var newOrders = item.Orders.ToList();


                        for (var i = 0; i < newOrders.Count; i++)
                        {
                            Order orderFromDb = await dbContext.Orders.FindAsync(newOrders[i].Id);
                            if (orderFromDb != null)
                            {
                                newOrders[i] = orderFromDb;
                            }
                        }
                        cpuFromDb.Orders = newOrders;


                        var newImages = item.Images.ToList();
                        for (var i = 0; i < newImages.Count; i++)
                        {
                            Image image = dbContext.Images.FirstOrDefault(x => x.Id == newImages[i].Id);
                            if (image != null)
                            {
                                newImages[i] = image;
                            }

                        }
                        cpuFromDb.Images = newImages;
                    }

                    await dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new ArgumentException("CPU with that id does not exist!");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
