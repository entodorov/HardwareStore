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
    public class StorageContext : IDB<Storage,int>
    {
        private readonly HardwareDBContext dbContext;

        public StorageContext(HardwareDBContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task CreateAsync(Storage item)
        {
            try
            {
                dbContext.Storages.Add(item);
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
                Storage storageFromDb = await ReadAsync(key);

                if (storageFromDb != null)
                {
                    dbContext.Storages.Remove(storageFromDb);
                    await dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new ArgumentException("Storage with that id does not exist!");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ICollection<Storage>> ReadAllAsync(bool useNavigationalProperties = false)
        {
            try
            {
                IQueryable<Storage> query = dbContext.Storages;

                if (useNavigationalProperties)
                {
                    query = query.Include(s => s.Orders)
                                 .Include(s => s.Images);
                }

                return await query.ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Storage> ReadAsync(int key, bool useNavigationalProperties = false)
        {
            try
            {
                IQueryable<Storage> query = dbContext.Storages;

                if (useNavigationalProperties)
                {
                    query = query.Include(s => s.Orders)
                                 .Include(s => s.Images);
                }

                return await query.FirstOrDefaultAsync(s => s.Id == key);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task UpdateAsync(Storage item, bool useNavigationalProperties = false)
        {
            try
            {
                Storage storageFromDb = await ReadAsync(item.Id, useNavigationalProperties);

                if (storageFromDb != null)
                {
                    storageFromDb.Brand = item.Brand;
                    storageFromDb.Model = item.Model;
                    storageFromDb.Price = item.Price;
                    storageFromDb.Description = item.Description;
                    storageFromDb.Icon_img = item.Icon_img;
                    storageFromDb.Capacity = item.Capacity;
                    storageFromDb.StorageType = item.StorageType;
                    storageFromDb.Interface = item.Interface;
                    storageFromDb.ReadSpeed = item.ReadSpeed;
                    storageFromDb.WriteSpeed = item.WriteSpeed;

                    if (useNavigationalProperties)
                    {
                        var originalOrders = storageFromDb.Orders.ToList();
                        var newOrders = item.Orders.ToList();


                        for (var i = 0; i < newOrders.Count; i++)
                        {
                            Order orderFromDb = await dbContext.Orders.FindAsync(newOrders[i].Id);
                            if (orderFromDb != null)
                            {
                                newOrders[i] = orderFromDb;
                            }
                        }
                        storageFromDb.Orders = newOrders;


                        var newImages = item.Images.ToList();
                        for (var i = 0; i < newImages.Count; i++)
                        {
                            Image image = dbContext.Images.FirstOrDefault(x => x.Id == newImages[i].Id);
                            if (image != null)
                            {
                                newImages[i] = image;
                            }

                        }
                        storageFromDb.Images = newImages;
                    }

                    await dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new ArgumentException("Storage with that id does not exist!");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
