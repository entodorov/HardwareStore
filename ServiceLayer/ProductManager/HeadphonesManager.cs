using BusinessLayer.Products;
using DataLayer.ProductContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.ProductManager
{
    public class HeadphonesManager
    {
        private readonly HeadphonesContext headphonesContext;

        public HeadphonesManager(HeadphonesContext headphonesContext)
        {
            this.headphonesContext = headphonesContext;
        }

        public async Task CreateAsync(Headphones item)
        {
            await headphonesContext.CreateAsync(item);
        }

        public async Task<Headphones> ReadAsync(int key, bool useNavigationalProperties = false)
        {
            return await headphonesContext.ReadAsync(key, useNavigationalProperties);
        }

        public async Task<ICollection<Headphones>> ReadAllAsync(bool useNavigationalProperties = false)
        {
            return await headphonesContext.ReadAllAsync(useNavigationalProperties);
        }

        public async Task UpdateAsync(Headphones item, bool useNavigationalProperties = false)
        {
            await headphonesContext.UpdateAsync(item, useNavigationalProperties);
        }

        public async Task DeleteAsync(int key)
        {
            await headphonesContext.DeleteAsync(key);
        }
    }
}
