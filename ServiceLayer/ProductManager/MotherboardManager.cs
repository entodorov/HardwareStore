using BusinessLayer.Products;
using DataLayer.ProductContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.ProductManager
{
    public class MotherboardManager
    {
        private readonly MotherboardContext motherboardContext;

        public MotherboardManager(MotherboardContext motherboardContext)
        {
            this.motherboardContext = motherboardContext;
        }

        public async Task CreateAsync(Motherboard item)
        {
            await motherboardContext.CreateAsync(item);
        }

        public async Task<Motherboard> ReadAsync(int key, bool useNavigationalProperties = false)
        {
            return await motherboardContext.ReadAsync(key, useNavigationalProperties);
        }

        public async Task<ICollection<Motherboard>> ReadAllAsync(bool useNavigationalProperties = false)
        {
            return await motherboardContext.ReadAllAsync(useNavigationalProperties);
        }

        public async Task UpdateAsync(Motherboard item, bool useNavigationalProperties = false)
        {
            await motherboardContext.UpdateAsync(item, useNavigationalProperties);
        }

        public async Task DeleteAsync(int key)
        {
            await motherboardContext.DeleteAsync(key);
        }
    }

}
