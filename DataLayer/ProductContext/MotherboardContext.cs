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
    public class MotherboardContext : IDB<Motherboard,int>
    {
        private readonly HardwareDBContext dbContext;

        public MotherboardContext(HardwareDBContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task CreateAsync(Motherboard item)
        {
            try
            {
                dbContext.Motherboards.Add(item);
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
                Motherboard motherboardFromDb = await ReadAsync(key);

                if (motherboardFromDb != null)
                {
                    dbContext.Motherboards.Remove(motherboardFromDb);
                    await dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new ArgumentException("Motherboard with that id does not exist!");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ICollection<Motherboard>> ReadAllAsync(bool useNavigationalProperties = false)
        {
            try
            {
                IQueryable<Motherboard> query = dbContext.Motherboards;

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

        public async Task<Motherboard> ReadAsync(int key, bool useNavigationalProperties = false)
        {
            try
            {
                IQueryable<Motherboard> query = dbContext.Motherboards;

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

        public async Task UpdateAsync(Motherboard item, bool useNavigationalProperties = false)
        {
            try
            {
                Motherboard motherboardFromDb = await ReadAsync(item.Id, useNavigationalProperties);

                if (motherboardFromDb != null)
                {
                    motherboardFromDb.Brand = item.Brand;
                    motherboardFromDb.Model = item.Model;
                    motherboardFromDb.Price = item.Price;
                    motherboardFromDb.Description = item.Description;
                    motherboardFromDb.Icon_img = item.Icon_img;
                    motherboardFromDb.FormFactor = item.FormFactor;
                    motherboardFromDb.SocketType = item.SocketType;
                    motherboardFromDb.Chipset = item.Chipset;
                    motherboardFromDb.MemorySlots = item.MemorySlots;
                    motherboardFromDb.MaxMemory = item.MaxMemory;
                    motherboardFromDb.ExpansionSlots = item.ExpansionSlots;

                    if (useNavigationalProperties)
                    {
                        var originalOrders = motherboardFromDb.Orders.ToList();
                        var newOrders = item.Orders.ToList();


                        for (var i = 0; i < newOrders.Count; i++)
                        {
                            Order orderFromDb = await dbContext.Orders.FindAsync(newOrders[i].Id);
                            if (orderFromDb != null)
                            {
                                newOrders[i] = orderFromDb;
                            }
                        }
                        motherboardFromDb.Orders = newOrders;


                        var newImages = item.Images.ToList();
                        for (var i = 0; i < newImages.Count; i++)
                        {
                            Image image = dbContext.Images.FirstOrDefault(x => x.Id == newImages[i].Id);
                            if (image != null)
                            {
                                newImages[i] = image;
                            }

                        }
                        motherboardFromDb.Images = newImages;
                    }

                    await dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new ArgumentException("Motherboard with that id does not exist!");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
