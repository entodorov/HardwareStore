using BusinessLayer.Products;
using DataLayer.ProductContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.ProductManager
{
    public class RAMManager
    {
        private readonly RAMContext ramContext;

        public RAMManager(RAMContext ramContext)
        {
            this.ramContext = ramContext;
        }

        public async Task CreateAsync(RAM item)
        {
            await ramContext.CreateAsync(item);
        }

        public async Task<RAM> ReadAsync(int key, bool useNavigationalProperties = false)
        {
            return await ramContext.ReadAsync(key, useNavigationalProperties);
        }

        public async Task<ICollection<RAM>> ReadAllAsync(bool useNavigationalProperties = false)
        {
            return await ramContext.ReadAllAsync(useNavigationalProperties);
        }

        public async Task UpdateAsync(RAM item, bool useNavigationalProperties = false)
        {
            await ramContext.UpdateAsync(item, useNavigationalProperties);
        }

        public async Task DeleteAsync(int key)
        {
            await ramContext.DeleteAsync(key);
        }
    }

}
