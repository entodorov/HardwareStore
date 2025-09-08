
using BusinessLayer.Products;
using DataLayer.ProductContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.ProductManager
{
    public class MouseManager
    {
        private readonly MouseContext mouseContext;

        public MouseManager(MouseContext mouseContext)
        {
            this.mouseContext = mouseContext;
        }

        public async Task CreateAsync(Mouse item)
        {
            await mouseContext.CreateAsync(item);
        }

        public async Task<Mouse> ReadAsync(int key, bool useNavigationalProperties = false)
        {
            return await mouseContext.ReadAsync(key, useNavigationalProperties);
        }

        public async Task<ICollection<Mouse>> ReadAllAsync(bool useNavigationalProperties = false)
        {
            return await mouseContext.ReadAllAsync(useNavigationalProperties);
        }

        public async Task UpdateAsync(Mouse item, bool useNavigationalProperties = false)
        {
            await mouseContext.UpdateAsync(item, useNavigationalProperties);
        }

        public async Task DeleteAsync(int key)
        {
            await mouseContext.DeleteAsync(key);
        }
    }
}
