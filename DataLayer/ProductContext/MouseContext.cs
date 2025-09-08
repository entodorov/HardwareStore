using BusinessLayer.Products;
using BusinessLayer;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.ProductContext
{
    public class MouseContext
    {
        private readonly HardwareDBContext dbContext;

        public MouseContext(HardwareDBContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task CreateAsync(Mouse item)
        {
            try
            {
                dbContext.Mouses.Add(item);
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
                Mouse mouseFromDb = await ReadAsync(key);

                if (mouseFromDb != null)
                {
                    dbContext.Mouses.Remove(mouseFromDb);
                    await dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new ArgumentException("Mouse with that id does not exist!");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ICollection<Mouse>> ReadAllAsync(bool useNavigationalProperties = false)
        {
            try
            {
                IQueryable<Mouse> query = dbContext.Mouses;

                if (useNavigationalProperties)
                {
                    query = query.Include(m => m.Orders)
                                 .Include(m => m.Images);
                }

                return await query.ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Mouse> ReadAsync(int key, bool useNavigationalProperties = false)
        {
            try
            {
                IQueryable<Mouse> query = dbContext.Mouses;

                if (useNavigationalProperties)
                {
                    query = query.Include(m => m.Orders)
                                 .Include(m => m.Images);
                }

                return await query.FirstOrDefaultAsync(m => m.Id == key);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task UpdateAsync(Mouse item, bool useNavigationalProperties = false)
        {
            try
            {
                Mouse mouseFromDb = await ReadAsync(item.Id, useNavigationalProperties);

                if (mouseFromDb != null)
                {
                    mouseFromDb.Brand = item.Brand;
                    mouseFromDb.Model = item.Model;
                    mouseFromDb.Price = item.Price;
                    mouseFromDb.Description = item.Description;
                    mouseFromDb.Icon_img = item.Icon_img;
                    mouseFromDb.Type = item.Type;
                    mouseFromDb.Buttons = item.Buttons;
                    
                    mouseFromDb.DPI = item.DPI;
                    

                    if (useNavigationalProperties)
                    {
                        var originalOrders = mouseFromDb.Orders.ToList();
                        var newOrders = item.Orders.ToList();

                        for (var i = 0; i < newOrders.Count; i++)
                        {
                            Order orderFromDb = await dbContext.Orders.FindAsync(newOrders[i].Id);
                            if (orderFromDb != null)
                            {
                                newOrders[i] = orderFromDb;
                            }
                        }
                        mouseFromDb.Orders = newOrders;

                        var newImages = item.Images.ToList();
                        for (var i = 0; i < newImages.Count; i++)
                        {
                            Image image = dbContext.Images.FirstOrDefault(x => x.Id == newImages[i].Id);
                            if (image != null)
                            {
                                newImages[i] = image;
                            }
                        }
                        mouseFromDb.Images = newImages;
                    }

                    await dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new ArgumentException("Mouse with that id does not exist!");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
