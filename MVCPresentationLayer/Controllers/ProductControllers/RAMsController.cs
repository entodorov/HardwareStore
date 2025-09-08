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
    public class RAMsController : Controller
    {
        private RAMManager ramManager;
        private IdentityManager identityManager;
        private OrderManager orderManager;
        private CartManager cartManager;

        public RAMsController(RAMManager ramManager, IdentityManager identityManager, OrderManager orderManager, CartManager cartManager)
        {
            this.ramManager = ramManager;
            this.identityManager = identityManager;
            this.orderManager = orderManager;
            this.cartManager = cartManager;
        }

        // GET: RAMs
        public async Task<IActionResult> Index()
        {
            LoadNavigationalProperties();
            return View(await ramManager.ReadAllAsync(true));
        }

        // GET: RAMs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ram = await ramManager.ReadAsync((int)id, true);
            if (ram == null)
            {
                return NotFound();
            }

            return View(ram);
        }

        // GET: RAMs/Create
        public IActionResult Create()
        {
            LoadNavigationalProperties();
            return View();
        }

        // POST: RAMs/Create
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
            RAMType ramType = RAMType.DDR4;
            if (Enum.TryParse(iformcollection["RAMType"], out RAMType parsedType))
            {
                ramType = parsedType;
            }

            RAM ram = new RAM(
                int.Parse(iformcollection["Size"]),
                int.Parse(iformcollection["Speed"]),
                ramType,
                iformcollection["Brand"],
                iformcollection["Model"],
                decimal.Parse(iformcollection["Price"]),
                Icon_img_bytes,
                iformcollection["Description"]);

            if (ModelState.IsValid)
            {
                await ramManager.CreateAsync(ram);
                return RedirectToAction(nameof(Index));
            }
            return View(ram);
        }

        // GET: RAMs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ram = await ramManager.ReadAsync((int)id, true);
            if (ram == null)
            {
                return NotFound();
            }
            LoadNavigationalProperties();
            return View(ram);
        }

        // POST: RAMs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IFormCollection iformcollection, IFormFile Icon_img)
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
            RAMType ramType = RAMType.DDR4;
            if (Enum.TryParse(iformcollection["RAMType"], out RAMType parsedType))
            {
                ramType = parsedType;
            }

            RAM ram = new RAM(
                int.Parse(iformcollection["Size"]),
                int.Parse(iformcollection["Speed"]),
                ramType,
                iformcollection["Brand"],
                iformcollection["Model"],
                decimal.Parse(iformcollection["Price"]),
                Icon_img_bytes,
                iformcollection["Description"]);
            ram.Id = id;

            if (id != ram.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await ramManager.UpdateAsync(ram);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await RAMExists(ram.Id))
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
            return View(ram);
        }

        // GET: RAMs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ram = await ramManager.ReadAsync((int)id);
            if (ram == null)
            {
                return NotFound();
            }

            return View(ram);
        }


        // POST: RAMs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await ramManager.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> RAMExists(int id)
        {
            return await ramManager.ReadAsync(id) is not null;
        }

        private void LoadNavigationalProperties()
        {
            var RAMTypeSelectList = Enum.GetValues(typeof(RAMType))
                                .Cast<RAMType>()
                                .Select(t => new SelectListItem
                                {
                                    Text = t.ToString(),
                                    Value = ((int)t).ToString()
                                });
            ViewData["RAMTypes"] = new SelectList(RAMTypeSelectList, "Value", "Text");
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
                Product ram = await ramManager.ReadAsync(id);
                Order order = new Order(ram, 1, ram.Price, OrderStatus.NotConfirmed, user);
                cart.Orders.Add(order);
                cart.Price += order.Price;
                await cartManager.UpdateAsync(cart);
            }


            return RedirectToAction("Details", "Carts");
        }

        public async Task<IActionResult> Search(string search)
        {
            search = search.ToLower();
            var products = await ramManager.ReadAllAsync();
            List<RAM> result = new List<RAM>();
            foreach (var product in products)
            {
                string productname = product.Brand + product.Model;
                productname = productname.ToLower();

                if (productname.Contains(search))
                {
                    result.Add(product);
                }
            }
            ViewData["IsSearch"] = true;

            return View("Index", result);

        }


        public async Task<IActionResult> Filter(int? minSize, int? maxSize, int? minSpeed, string ramType)
        {
            var products = await ramManager.ReadAllAsync(); 
            List<RAM> result = new List<RAM>();

            foreach (var product in products)
            {
                if (minSize.HasValue && product.Size < minSize.Value)
                    continue;
                if (maxSize.HasValue && product.Size > maxSize.Value)
                    continue;

                if (minSpeed.HasValue && product.Speed < minSpeed.Value)
                    continue;
                
                if (!string.IsNullOrEmpty(ramType) && ramType != "All")
                {
                    if (!Enum.TryParse(ramType, out RAMType parsedRamType))
                    {
                        continue; 
                    }

                    if (product.RAMType != parsedRamType)
                        continue;
                }

                result.Add(product);
            }

            LoadNavigationalProperties();
            ViewData["MinSize"] = minSize;   
            ViewData["MaxSize"] = maxSize;  
            ViewData["MinSpeed"] = minSpeed; 
            ViewData["RAMType"] = ramType;
            return View("Index", result); 
        }



        public async Task<IActionResult> AdminPanel()
        {
            return View(await ramManager.ReadAllAsync());
        }
    }
}
