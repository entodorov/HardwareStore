using BusinessLayer.Products;
using DataLayer.ProductContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.ProductManager
{
    public class KeyboardManager
    {
        private readonly KeyboardContext keyboardContext;

        public KeyboardManager(KeyboardContext keyboardContext)
        {
            this.keyboardContext = keyboardContext;
        }

        public async Task CreateAsync(Keyboard item)
        {
            await keyboardContext.CreateAsync(item);
        }

        public async Task<Keyboard> ReadAsync(int key, bool useNavigationalProperties = false)
        {
            return await keyboardContext.ReadAsync(key, useNavigationalProperties);
        }

        public async Task<ICollection<Keyboard>> ReadAllAsync(bool useNavigationalProperties = false)
        {
            return await keyboardContext.ReadAllAsync(useNavigationalProperties);
        }

        public async Task UpdateAsync(Keyboard item, bool useNavigationalProperties = false)
        {
            await keyboardContext.UpdateAsync(item, useNavigationalProperties);
        }

        public async Task DeleteAsync(int key)
        {
            await keyboardContext.DeleteAsync(key);
        }
    }
}
