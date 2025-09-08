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
    public class HeadphonesContext
    {
        private readonly HardwareDBContext dbContext;

        public HeadphonesContext(HardwareDBContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task CreateAsync(Headphones item)
        {
            try
            {
                dbContext.Headphones.Add(item);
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
                Headphones headphonesFromDb = await ReadAsync(key);

                if (headphonesFromDb != null)
                {
                    dbContext.Headphones.Remove(headphonesFromDb);
                    await dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new ArgumentException("Headphones with that id does not exist!");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<ICollection<Headphones>> ReadAllAsync(bool useNavigationalProperties = false)
        {
            try
            {
                IQueryable<Headphones> query = dbContext.Headphones;

                if (useNavigationalProperties)
                {
                    query = query.Include(h => h.Orders)
                                 .Include(h => h.Images);
                }

                return await query.ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Headphones> ReadAsync(int key, bool useNavigationalProperties = false)
        {
            try
            {
                IQueryable<Headphones> query = dbContext.Headphones;

                if (useNavigationalProperties)
                {
                    query = query.Include(h => h.Orders)
                                 .Include(h => h.Images);
                }

                return await query.FirstOrDefaultAsync(h => h.Id == key);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task UpdateAsync(Headphones item, bool useNavigationalProperties = false)
        {
            try
            {
                Headphones headphonesFromDb = await ReadAsync(item.Id, useNavigationalProperties);

                if (headphonesFromDb != null)
                {
                    headphonesFromDb.Brand = item.Brand;
                    headphonesFromDb.Model = item.Model;
                    headphonesFromDb.Price = item.Price;
                    headphonesFromDb.Description = item.Description;
                    headphonesFromDb.Icon_img = item.Icon_img;
                    headphonesFromDb.Type = item.Type;
                    headphonesFromDb.CableLength = item.CableLength;
                    headphonesFromDb.MaxDB = item.MaxDB;
                    headphonesFromDb.HeadphonesType = item.HeadphonesType;
                    

                    if (useNavigationalProperties)
                    {
                        var originalOrders = headphonesFromDb.Orders.ToList();
                        var newOrders = item.Orders.ToList();

                        for (var i = 0; i < newOrders.Count; i++)
                        {
                            Order orderFromDb = await dbContext.Orders.FindAsync(newOrders[i].Id);
                            if (orderFromDb != null)
                            {
                                newOrders[i] = orderFromDb;
                            }
                        }
                        headphonesFromDb.Orders = newOrders;

                        var newImages = item.Images.ToList();
                        for (var i = 0; i < newImages.Count; i++)
                        {
                            Image image = dbContext.Images.FirstOrDefault(x => x.Id == newImages[i].Id);
                            if (image != null)
                            {
                                newImages[i] = image;
                            }
                        }
                        headphonesFromDb.Images = newImages;
                    }

                    await dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new ArgumentException("Headphones with that id does not exist!");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
