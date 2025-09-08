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
using BusinessLayer;
using System.Security.Claims;

namespace MVCPresentationLayer.Controllers.ProductControllers
{
    public class GPUsController : Controller
    {
        private GPUManager gpuManager;
        private IdentityManager identityManager;
        private OrderManager orderManager;
        private CartManager cartManager;

        public GPUsController(GPUManager gpuManager, IdentityManager identityManager, OrderManager orderManager, CartManager cartManager)
        {
            this.gpuManager = gpuManager;
            this.identityManager = identityManager;
            this.orderManager = orderManager;
            this.cartManager = cartManager;
        }

        public async Task<IActionResult> Index()
        {
            LoadNavigationalProperties();
            return View(await gpuManager.ReadAllAsync(true));
        }

        // GET: GPUs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gpu = await gpuManager.ReadAsync((int)id, true);
            if (gpu == null)
            {
                return NotFound();
            }
            
            return View(gpu);
        }

        // GET: GPUs/Create
        public IActionResult Create()
        {
            LoadNavigationalProperties();
            return View();
        }

        // POST: GPUs/Create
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

            GPUMemoryType memoryType;
            Enum.TryParse(iformcollection["MemoryType"], out memoryType);

            GPU gpu = new GPU(
                double.Parse(iformcollection["CoreClockSpeed"]),
                iformcollection["Brand"],
                iformcollection["Model"],
                int.Parse(iformcollection["MemorySize"]),
                memoryType,
                decimal.Parse(iformcollection["Price"]),
                Icon_img_bytes,
                iformcollection["Description"]
            );

            if (ModelState.IsValid)
            {
                await gpuManager.CreateAsync(gpu);
                return RedirectToAction(nameof(Index));
            }
            return View(gpu);
        }

        
        // GET: GPUs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gpu = await gpuManager.ReadAsync((int)id, true);
            if (gpu == null)
            {
                return NotFound();
            }
            LoadNavigationalProperties();
            return View(gpu);
        }

        // POST: GPUs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IFormCollection iformcollection, IFormFile Icon_img)
        {
            bool useNavigationalProperties = false;
            byte[] Icon_img_bytes = Array.Empty<byte>();
            if (Icon_img.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await Icon_img.CopyToAsync(memoryStream);
                    if (memoryStream.Length < 2097152)
                    {
                        useNavigationalProperties = true;
                        Icon_img_bytes = memoryStream.ToArray();
                    }
                }
            }

            GPUMemoryType memoryType;
            Enum.TryParse(iformcollection["MemoryType"], out memoryType);

            GPU gpu = new GPU(
                double.Parse(iformcollection["CoreClockSpeed"]),
                iformcollection["Brand"],
                iformcollection["Model"],
                int.Parse(iformcollection["MemorySize"]),
                memoryType,
                decimal.Parse(iformcollection["Price"]),
                Icon_img_bytes,
                iformcollection["Description"]
            );
            gpu.Id = id; 

            if (id != gpu.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await gpuManager.UpdateAsync(gpu,useNavigationalProperties);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await GPUExists(gpu.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(gpu);
        }

        // GET: GPUs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gpu = await gpuManager.ReadAsync((int)id);
            if (gpu == null)
            {
                return NotFound();
            }

            return View(gpu);
        }

        // POST: GPUs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await gpuManager.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> GPUExists(int id)
        {
            return await gpuManager.ReadAsync(id) is not null;
        }

        public async Task<IActionResult> AddToCart(int id)
        {
            User user = await identityManager.ReadAsync(User.FindFirstValue(ClaimTypes.NameIdentifier), true);
            if (user == null)
            {
                return RedirectToPage("/Account/Login", new { Area = "Identity" });
            }

            Cart cart = await cartManager.ReadAsync(user.Cart.Id, true);
            List<Order> saved = cart.Orders;
            if (saved.FirstOrDefault(x => x.Product.Id == id) == null)
            {
                Product gpu = await gpuManager.ReadAsync(id);
                Order order = new Order(gpu, 1, gpu.Price, OrderStatus.NotConfirmed, user);
                cart.Orders.Add(order);
                cart.Price += order.Price;
                await cartManager.UpdateAsync(cart);
            }

            return RedirectToAction("Details", "Carts");
        }

        private void LoadNavigationalProperties()
        {
            var GPUMemoryTypeSelectList = Enum.GetValues(typeof(GPUMemoryType))
                                .Cast<GPUMemoryType>()
                                .Select(s => new SelectListItem
                                {
                                    Text = s.ToString(),
                                    Value = ((int)s).ToString() 
                                });
            ViewData["MemoryTypes"] = new SelectList(GPUMemoryTypeSelectList, "Value", "Text");
        }


        public async Task<IActionResult> Search(string search)
        {
            search = search.ToLower();
            var products = await gpuManager.ReadAllAsync();
            List<GPU> result = new List<GPU>();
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


        public async Task<IActionResult> Filter(double? minCoreClockSpeed, double? maxCoreClockSpeed, int? minMemorySize, int? maxMemorySize, string memoryType)
        {
            var products = await gpuManager.ReadAllAsync();
            List<GPU> result = new List<GPU>();
            foreach (var product in products)
            {
                if (minCoreClockSpeed.HasValue && product.CoreClockSpeed < minCoreClockSpeed) continue;
                if (maxCoreClockSpeed.HasValue && product.CoreClockSpeed > maxCoreClockSpeed) continue;
                if (minMemorySize.HasValue && product.MemorySize < minMemorySize) continue;
                if (maxMemorySize.HasValue && product.MemorySize > maxMemorySize) continue;
                if(memoryType != "All")
                { 
                    GPUMemoryType gpuMemoryType;
                    if (!Enum.TryParse(memoryType, out GPUMemoryType parsedMemoryType))
                    {
                        parsedMemoryType = product.MemoryType; 
                    }
                    if (parsedMemoryType != product.MemoryType) continue;
                }

                result.Add(product);
            }
            
            LoadNavigationalProperties();
            ViewData["MinCoreClockSpeed"] = minCoreClockSpeed.ToString().Replace(",", ".");
            ViewData["MaxCoreClockSpeed"] = maxCoreClockSpeed.ToString().Replace(",", ".");
            ViewData["MinMemorySize"] = minMemorySize;
            ViewData["MaxMemorySize"] = maxMemorySize;
            ViewData["MemoryType"] = memoryType;
            return View("Index", result); 
        }



        public async Task<IActionResult> AdminPanel()
        {
            return View(await gpuManager.ReadAllAsync());
        }
    }
}
