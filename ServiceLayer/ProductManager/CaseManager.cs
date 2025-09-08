using BusinessLayer.Products;
using DataLayer.ProductContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceLayer.ProductManager
{
    public class CaseManager
    {
        private readonly CaseContext caseContext;

        public CaseManager(CaseContext caseContext)
        {
            this.caseContext = caseContext;
        }

        public async Task CreateAsync(Case item)
        {
            await caseContext.CreateAsync(item);
        }

        public async Task<Case> ReadAsync(int key, bool useNavigationalProperties = false)
        {
            return await caseContext.ReadAsync(key, useNavigationalProperties);
        }

        public async Task<ICollection<Case>> ReadAllAsync(bool useNavigationalProperties = false)
        {
            return await caseContext.ReadAllAsync(useNavigationalProperties);
        }

        public async Task UpdateAsync(Case item, bool useNavigationalProperties = false)
        {
            await caseContext.UpdateAsync(item, useNavigationalProperties);
        }

        public async Task DeleteAsync(int key)
        {
            await caseContext.DeleteAsync(key);
        }
    }
}
