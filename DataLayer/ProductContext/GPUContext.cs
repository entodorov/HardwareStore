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
    public class GPUContext : IDB<GPU,int>
    {
        private readonly HardwareDBContext dbContext;

        public GPUContext(HardwareDBContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task CreateAsync(GPU item)
        {
            try
            {
                dbContext.GPUs.Add(item);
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
                GPU gpuFromDb = await ReadAsync(key);

                if (gpuFromDb != null)
                {
                    dbContext.GPUs.Remove(gpuFromDb);
                    await dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new ArgumentException("GPU with that id does not exist!");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ICollection<GPU>> ReadAllAsync(bool useNavigationalProperties = false)
        {
            try
            {
                IQueryable<GPU> query = dbContext.GPUs;

                if (useNavigationalProperties)
                {
                    query = query.Include(g => g.Orders)
                                 .Include(g => g.Images);
                }

                return await query.ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<GPU> ReadAsync(int key, bool useNavigationalProperties = false)
        {
            try
            {
                IQueryable<GPU> query = dbContext.GPUs;

                if (useNavigationalProperties)
                {
                    query = query.Include(g => g.Orders)
                                 .Include(g => g.Images);
                }

                return await query.FirstOrDefaultAsync(g => g.Id == key);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task UpdateAsync(GPU item, bool useNavigationalProperties = false)
        {
            try
            {
                GPU gpuFromDb = await ReadAsync(item.Id, useNavigationalProperties);

                if (gpuFromDb != null)
                {
                    gpuFromDb.Brand = item.Brand;
                    gpuFromDb.Model = item.Model;
                    gpuFromDb.Price = item.Price;
                    gpuFromDb.Description = item.Description;
                    gpuFromDb.Icon_img = item.Icon_img;
                    gpuFromDb.CoreClockSpeed = item.CoreClockSpeed;
                    gpuFromDb.MemorySize = item.MemorySize;
                    gpuFromDb.MemoryType = item.MemoryType;

                    if (useNavigationalProperties)
                    {
                        var originalOrders = gpuFromDb.Orders.ToList();
                        var newOrders = item.Orders.ToList();


                        for (var i = 0; i < newOrders.Count; i++)
                        {
                            Order orderFromDb = await dbContext.Orders.FindAsync(newOrders[i].Id);
                            if (orderFromDb != null)
                            {
                                newOrders[i] = orderFromDb;
                            }
                        }
                        gpuFromDb.Orders = newOrders;


                        var newImages = item.Images.ToList();
                        for (var i = 0; i < newImages.Count; i++)
                        {
                            Image image = dbContext.Images.FirstOrDefault(x => x.Id == newImages[i].Id);
                            if (image != null)
                            {
                                newImages[i] = image;
                            }

                        }
                        gpuFromDb.Images = newImages;
                    }

                    await dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new ArgumentException("GPU with that id does not exist!");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
