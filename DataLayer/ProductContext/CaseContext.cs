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
    public class CaseContext : IDB<Case,int>
    {
        private readonly HardwareDBContext dbContext;

        public CaseContext(HardwareDBContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task CreateAsync(Case item)
        {
            try
            {
                dbContext.Cases.Add(item);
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
                Case caseFromDb = await ReadAsync(key);

                if (caseFromDb != null)
                {
                    dbContext.Cases.Remove(caseFromDb);
                    await dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new ArgumentException("Case with that id does not exist!");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ICollection<Case>> ReadAllAsync(bool useNavigationalProperties = false)
        {
            try
            {
                IQueryable<Case> query = dbContext.Cases;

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

        public async Task<Case> ReadAsync(int key, bool useNavigationalProperties = false)
        {
            try
            {
                IQueryable<Case> query = dbContext.Cases;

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

        public async Task UpdateAsync(Case item, bool useNavigationalProperties = false)
        {
            try
            {
                Case caseFromDb = await ReadAsync(item.Id, useNavigationalProperties);

                if (caseFromDb != null)
                {
                    caseFromDb.Brand = item.Brand;
                    caseFromDb.Model = item.Model;
                    caseFromDb.Price = item.Price;
                    caseFromDb.Description = item.Description;
                    caseFromDb.Icon_img = item.Icon_img;
                    caseFromDb.FormFactor = item.FormFactor;
                    caseFromDb.Dimensions = item.Dimensions;
                    caseFromDb.ExpansionSlots = item.ExpansionSlots;
                    
                    caseFromDb.IncludedFans = item.IncludedFans;

                    if (useNavigationalProperties)
                    {
                        
                        var originalOrders = caseFromDb.Orders.ToList();
                        var newOrders = item.Orders.ToList();


                        for (var i = 0; i < newOrders.Count; i++)
                        {
                            Order orderFromDb = await dbContext.Orders.FindAsync(newOrders[i].Id);
                            if (orderFromDb != null)
                            {
                                newOrders[i] = orderFromDb;
                            }
                        }
                        caseFromDb.Orders = newOrders;


                        var newImages = item.Images.ToList();
                        for (var i = 0; i < newImages.Count; i++)
                        {
                            Image image = dbContext.Images.FirstOrDefault(x => x.Id == newImages[i].Id);
                            if (image != null)
                            {
                                newImages[i] = image;
                            }

                        }
                        caseFromDb.Images = newImages;
                    }

                    await dbContext.SaveChangesAsync();
                }
                else
                {
                    throw new ArgumentException("Case with that id does not exist!");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
