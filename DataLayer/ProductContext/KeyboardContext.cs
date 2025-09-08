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
    public class KeyboardContext
    {
        private readonly HardwareDBContext dbContext;

        public KeyboardContext(HardwareDBContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task CreateAsync(Keyboard item)
        {
            try
            {
                dbContext.Keyboards.Add(item);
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
                Keyboard keyboardFromDb = await ReadAsync(key);

                if (keyboardFromDb != null)
                {
                    dbContext.Keyboards.Remove(keyboardFromDb);
                    await dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new ArgumentException("Keyboard with that id does not exist!");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ICollection<Keyboard>> ReadAllAsync(bool useNavigationalProperties = false)
        {
            try
            {
                IQueryable<Keyboard> query = dbContext.Keyboards;

                if (useNavigationalProperties)
                {
                    query = query.Include(k => k.Orders)
                                 .Include(k => k.Images);
                }

                return await query.ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Keyboard> ReadAsync(int key, bool useNavigationalProperties = false)
        {
            try
            {
                IQueryable<Keyboard> query = dbContext.Keyboards;

                if (useNavigationalProperties)
                {
                    query = query.Include(k => k.Orders)
                                 .Include(k => k.Images);
                }

                return await query.FirstOrDefaultAsync(k => k.Id == key);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task UpdateAsync(Keyboard item, bool useNavigationalProperties = false)
        {
            try
            {
                Keyboard keyboardFromDb = await ReadAsync(item.Id, useNavigationalProperties);

                if (keyboardFromDb != null)
                {
                    keyboardFromDb.Brand = item.Brand;
                    keyboardFromDb.Model = item.Model;
                    keyboardFromDb.Price = item.Price;
                    keyboardFromDb.Description = item.Description;
                    keyboardFromDb.Icon_img = item.Icon_img;
                    keyboardFromDb.Type = item.Type;
                    keyboardFromDb.KeyboardType = item.KeyboardType;
                    keyboardFromDb.SwitchType = item.SwitchType;
                    

                    if (useNavigationalProperties)
                    {
                        var originalOrders = keyboardFromDb.Orders.ToList();
                        var newOrders = item.Orders.ToList();

                        for (var i = 0; i < newOrders.Count; i++)
                        {
                            Order orderFromDb = await dbContext.Orders.FindAsync(newOrders[i].Id);
                            if (orderFromDb != null)
                            {
                                newOrders[i] = orderFromDb;
                            }
                        }
                        keyboardFromDb.Orders = newOrders;

                        var newImages = item.Images.ToList();
                        for (var i = 0; i < newImages.Count; i++)
                        {
                            Image image = dbContext.Images.FirstOrDefault(x => x.Id == newImages[i].Id);
                            if (image != null)
                            {
                                newImages[i] = image;
                            }
                        }
                        keyboardFromDb.Images = newImages;
                    }

                    await dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new ArgumentException("Keyboard with that id does not exist!");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
