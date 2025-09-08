using BusinessLayer.Products;
using DataLayer.ProductContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.ProductManager
{
    public class CPUManager
    {
        private readonly CPUContext cpuContext;

        public CPUManager(CPUContext cpuContext)
        {
            this.cpuContext = cpuContext;
        }

        public async Task CreateAsync(CPU item)
        {
            await cpuContext.CreateAsync(item);
        }

        public async Task<CPU> ReadAsync(int key, bool useNavigationalProperties = false)
        {
            return await cpuContext.ReadAsync(key, useNavigationalProperties);
        }

        public async Task<ICollection<CPU>> ReadAllAsync(bool useNavigationalProperties = false)
        {
            return await cpuContext.ReadAllAsync(useNavigationalProperties);
        }

        public async Task UpdateAsync(CPU item, bool useNavigationalProperties = false)
        {
            await cpuContext.UpdateAsync(item, useNavigationalProperties);
        }

        public async Task DeleteAsync(int key)
        {
            await cpuContext.DeleteAsync(key);
        }
    }

}
