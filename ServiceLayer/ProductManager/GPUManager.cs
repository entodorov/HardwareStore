using BusinessLayer.Products;
using DataLayer.ProductContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.ProductManager
{
    public class GPUManager
    {
        private readonly GPUContext gpuContext;

        public GPUManager(GPUContext gpuContext)
        {
            this.gpuContext = gpuContext;
        }

        public async Task CreateAsync(GPU item)
        {
            await gpuContext.CreateAsync(item);
        }

        public async Task<GPU> ReadAsync(int key, bool useNavigationalProperties = false)
        {
            return await gpuContext.ReadAsync(key, useNavigationalProperties);
        }

        public async Task<ICollection<GPU>> ReadAllAsync(bool useNavigationalProperties = false)
        {
            return await gpuContext.ReadAllAsync(useNavigationalProperties);
        }

        public async Task UpdateAsync(GPU item, bool useNavigationalProperties = false)
        {
            await gpuContext.UpdateAsync(item, useNavigationalProperties);
        }

        public async Task DeleteAsync(int key)
        {
            await gpuContext.DeleteAsync(key);
        }
    }

}
