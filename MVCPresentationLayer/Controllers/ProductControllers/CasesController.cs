using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BusinessLayer.Products;
using DataLayer;
using ServiceLayer.ProductManager;
using ServiceLayer;
using BusinessLayer.Enums;

namespace MVCPresentationLayer.Controllers.ProductControllers
{
    public class CasesController : Controller
    {
        private CaseManager caseManager;
        private IdentityManager identityManager;
        private OrderManager orderManager;
        private CartManager cartManager;

        public CasesController(CaseManager caseManager, IdentityManager identityManager, OrderManager orderManager, CartManager cartManager)
        {
            this.caseManager = caseManager;
            this.identityManager = identityManager;
            this.orderManager = orderManager;
            this.cartManager = cartManager;
        }

        // GET: Cases
        public async Task<IActionResult> Index()
        {
            LoadNavigationalProperties();
            return View(await caseManager.ReadAllAsync(true));
        }

        // GET: Cases/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var caseItem = await caseManager.ReadAsync((int)id, true);
            if (caseItem == null)
            {
                return NotFound();
            }

            return View(caseItem);
        }

        // GET: Cases/Create
        public IActionResult Create()
        {
            LoadNavigationalProperties ();
            return View();
        }

        // POST: Cases/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IFormCollection iformcollection, IFormFile Icon_img)
        {
            byte[] Icon_img_bytes = Array.Empty<byte>();
            if (Icon_img.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await Icon_img.CopyToAsync(memoryStream);
                    if (memoryStream.Length < 2097152) 
                    {
                        Icon_img_bytes = memoryStream.ToArray();
                    }
                }
            }
            FormFactor formFactor;
            Enum.TryParse(iformcollection["FormFactor"], out formFactor);

            Case caseItem = new Case(
                formFactor,
                iformcollection["Dimensions"],
                iformcollection["ExpansionSlots"],
                
                int.Parse(iformcollection["IncludedFans"]),
                iformcollection["Brand"],
                iformcollection["Model"],
                decimal.Parse(iformcollection["Price"]),
                Icon_img_bytes,
                iformcollection["Description"]
            );

            if (ModelState.IsValid)
            {
                await caseManager.CreateAsync(caseItem);
                return RedirectToAction(nameof(Index));
            }
            LoadNavigationalProperties();
            return View(caseItem);
        }

        // GET: Cases/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var caseItem = await caseManager.ReadAsync((int)id, true);
            if (caseItem == null)
            {
                return NotFound();
            }
            LoadNavigationalProperties ();
            return View(caseItem);
        }

        // POST: Cases/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IFormCollection iformcollection, IFormFile Icon_img)
        {
            if (!await CaseExists(id))
            {
                return NotFound();
            }

            byte[] Icon_img_bytes = Array.Empty<byte>();
            if (Icon_img.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await Icon_img.CopyToAsync(memoryStream);
                    if (memoryStream.Length < 2097152) 
                    {
                        Icon_img_bytes = memoryStream.ToArray();
                    }
                }
            }
            FormFactor formFactor;
            Enum.TryParse(iformcollection["FormFactor"], out formFactor);

            Case caseItem = new Case(
                formFactor,
                iformcollection["Dimensions"],
                iformcollection["ExpansionSlots"],
                
                int.Parse(iformcollection["IncludedFans"]),
                iformcollection["Brand"],
                iformcollection["Model"],
                decimal.Parse(iformcollection["Price"]),
                Icon_img_bytes,
                iformcollection["Description"]
            );
            caseItem.Id = id; 

            if (ModelState.IsValid)
            {
                try
                {
                    await caseManager.UpdateAsync(caseItem);
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await CaseExists(caseItem.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            LoadNavigationalProperties ();
            return View(caseItem);
        }

        // GET: Cases/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var caseItem = await caseManager.ReadAsync((int)id);
            if (caseItem == null)
            {
                return NotFound();
            }

            return View(caseItem);
        }

        // POST: Cases/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await caseManager.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> CaseExists(int id)
        {
            return await caseManager.ReadAsync(id) != null;
        }

        private void LoadNavigationalProperties ()
        {
            var FormFactorSelectList = Enum.GetValues(typeof(FormFactor))
                                   .Cast<FormFactor>()
                                   .Select(ff => new SelectListItem
                                   {
                                       Text = ff.ToString(),
                                       Value = ((int)ff).ToString()
                                   });
            ViewData["FormFactors"] = new SelectList(FormFactorSelectList, "Value", "Text");
        }

        public async Task<IActionResult> Search(string search)
        {
            search = search.ToLower();
            var products = await caseManager.ReadAllAsync();
            List<Case> result = new List<Case>();
            foreach (var product in products)
            {
                string productname = product.Brand + product.Model;
                productname = productname.ToLower();

                if (productname.Contains(search))
                {
                    result.Add(product);
                }
            }
            LoadNavigationalProperties();
            ViewData["IsSearch"] = true;
            return View("Index", result);

        }

        public async Task<IActionResult> Filter(string formFactor, int? minExpansionSlots, int? maxExpansionSlots, int? minIncludedFans)
        {
            var products = await caseManager.ReadAllAsync(); 
            List<Case> result = new List<Case>();
            foreach (var product in products)
            {
                if (!string.IsNullOrEmpty(formFactor) && formFactor != "All")
                {
                    FormFactor caseFormFactor;
                    if (!Enum.TryParse(formFactor, out FormFactor parsedFormFactor))
                    {
                        parsedFormFactor = product.FormFactor;
                    }
                    if (parsedFormFactor != product.FormFactor) continue;
                }
                if (minExpansionSlots.HasValue && int.Parse(product.ExpansionSlots) < minExpansionSlots.Value) continue;
                if (maxExpansionSlots.HasValue && int.Parse(product.ExpansionSlots) > maxExpansionSlots.Value) continue;
                if (minIncludedFans.HasValue && product.IncludedFans < minIncludedFans.Value) continue;

                result.Add(product);
            }
            
            LoadNavigationalProperties();
            ViewData["FormFactor"] = formFactor;
            ViewData["MinExpansionSlots"] = minExpansionSlots;
            ViewData["MaxExpansionSlots"] = maxExpansionSlots;
            ViewData["MinIncludedFans"] = minIncludedFans;
            return View("Index", result); 
        }

        public async Task<IActionResult> AdminPanel()
        {
            return View(await caseManager.ReadAllAsync());
        }

    }
}
