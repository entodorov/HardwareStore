using BusinessLayer.Products;
using DataLayer.ProductContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.ProductManager
{
    public class StorageManager
    {
        private readonly StorageContext storageContext;

        public StorageManager(StorageContext storageContext)
        {
            this.storageContext = storageContext;
        }

        public async Task CreateAsync(Storage item)
        {
            await storageContext.CreateAsync(item);
        }

        public async Task<Storage> ReadAsync(int key, bool useNavigationalProperties = false)
        {
            return await storageContext.ReadAsync(key, useNavigationalProperties);
        }

        public async Task<ICollection<Storage>> ReadAllAsync(bool useNavigationalProperties = false)
        {
            return await storageContext.ReadAllAsync(useNavigationalProperties);
        }

        public async Task UpdateAsync(Storage item, bool useNavigationalProperties = false)
        {
            await storageContext.UpdateAsync(item, useNavigationalProperties);
        }

        public async Task DeleteAsync(int key)
        {
            await storageContext.DeleteAsync(key);
        }
    }

}
