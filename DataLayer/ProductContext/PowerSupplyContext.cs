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
    public class PowerSupplyContext : IDB<PowerSupply,int>
    {
        private readonly HardwareDBContext dbContext;

        public PowerSupplyContext(HardwareDBContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task CreateAsync(PowerSupply item)
        {
            try
            {
                dbContext.PowerSupplies.Add(item);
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
                PowerSupply powerSupplyFromDb = await ReadAsync(key);

                if (powerSupplyFromDb != null)
                {
                    dbContext.PowerSupplies.Remove(powerSupplyFromDb);
                    await dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new ArgumentException("PowerSupply with that id does not exist!");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ICollection<PowerSupply>> ReadAllAsync(bool useNavigationalProperties = false)
        {
            try
            {
                IQueryable<PowerSupply> query = dbContext.PowerSupplies;

                if (useNavigationalProperties)
                {
                    query = query.Include(p => p.Orders)
                                 .Include(p => p.Images);
                }

                return await query.ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<PowerSupply> ReadAsync(int key, bool useNavigationalProperties = false)
        {
            try
            {
                IQueryable<PowerSupply> query = dbContext.PowerSupplies;

                if (useNavigationalProperties)
                {
                    query = query.Include(p => p.Orders)
                                 .Include(p => p.Images);
                }

                return await query.FirstOrDefaultAsync(p => p.Id == key);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task UpdateAsync(PowerSupply item, bool useNavigationalProperties = false)
        {
            try
            {
                PowerSupply powerSupplyFromDb = await ReadAsync(item.Id, useNavigationalProperties);

                if (powerSupplyFromDb != null)
                {
                    powerSupplyFromDb.Brand = item.Brand;
                    powerSupplyFromDb.Model = item.Model;
                    powerSupplyFromDb.Price = item.Price;
                    powerSupplyFromDb.Description = item.Description;
                    powerSupplyFromDb.Icon_img = item.Icon_img;
                    powerSupplyFromDb.Power = item.Power;
                    powerSupplyFromDb.EfficiencyRating = item.EfficiencyRating;
                    powerSupplyFromDb.FormFactor = item.FormFactor;
                    

                    if (useNavigationalProperties)
                    {
                        var originalOrders = powerSupplyFromDb.Orders.ToList();
                        var newOrders = item.Orders.ToList();


                        for (var i = 0; i < newOrders.Count; i++)
                        {
                            Order orderFromDb = await dbContext.Orders.FindAsync(newOrders[i].Id);
                            if (orderFromDb != null)
                            {
                                newOrders[i] = orderFromDb;
                            }
                        }
                        powerSupplyFromDb.Orders = newOrders;


                        var newImages = item.Images.ToList();
                        for (var i = 0; i < newImages.Count; i++)
                        {
                            Image image = dbContext.Images.FirstOrDefault(x => x.Id == newImages[i].Id);
                            if (image != null)
                            {
                                newImages[i] = image;
                            }

                        }
                        powerSupplyFromDb.Images = newImages;
                    }

                    await dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new ArgumentException("PowerSupply with that id does not exist!");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
