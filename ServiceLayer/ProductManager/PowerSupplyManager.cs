using BusinessLayer.Products;
using DataLayer.ProductContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.ProductManager
{
    public class PowerSupplyManager
    {
        private readonly PowerSupplyContext powerSupplyContext;

        public PowerSupplyManager(PowerSupplyContext powerSupplyContext)
        {
            this.powerSupplyContext = powerSupplyContext;
        }

        public async Task CreateAsync(PowerSupply item)
        {
            await powerSupplyContext.CreateAsync(item);
        }

        public async Task<PowerSupply> ReadAsync(int key, bool useNavigationalProperties = false)
        {
            return await powerSupplyContext.ReadAsync(key, useNavigationalProperties);
        }

        public async Task<ICollection<PowerSupply>> ReadAllAsync(bool useNavigationalProperties = false)
        {
            return await powerSupplyContext.ReadAllAsync(useNavigationalProperties);
        }

        public async Task UpdateAsync(PowerSupply item, bool useNavigationalProperties = false)
        {
            await powerSupplyContext.UpdateAsync(item, useNavigationalProperties);
        }

        public async Task DeleteAsync(int key)
        {
            await powerSupplyContext.DeleteAsync(key);
        }
    }

}
