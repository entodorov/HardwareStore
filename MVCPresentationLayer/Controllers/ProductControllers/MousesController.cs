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
    public class MousesController : Controller
    {
        private MouseManager mouseManager;
        private IdentityManager identityManager;
        private OrderManager orderManager;
        private CartManager cartManager;

        public MousesController(MouseManager mouseManager, IdentityManager identityManager, OrderManager orderManager, CartManager cartManager)
        {
            this.mouseManager = mouseManager;
            this.identityManager = identityManager;
            this.orderManager = orderManager;
            this.cartManager = cartManager;
        }

        // GET: Mouses
        public async Task<IActionResult> Index()
        {
            return View(await mouseManager.ReadAllAsync(true));
        }

        // GET: Mice/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mouse = await mouseManager.ReadAsync((int)id, true);
            if (mouse == null)
            {
                return NotFound();
            }

            return View(mouse);
        }

        // GET: Mouses/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Mouses/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IFormCollection iformcollection, IFormFile Icon_img)
        {
            byte[] Icon_img_bytes = Array.Empty<byte>();
            if (Icon_img != null && Icon_img.Length > 0)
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

            Mouse mouse = new Mouse
            {
                Buttons = int.Parse(iformcollection["Buttons"]),
                DPI = int.Parse(iformcollection["DPI"]),
                Brand = iformcollection["Brand"],
                Model = iformcollection["Model"],
                Price = decimal.Parse(iformcollection["Price"]),
                Icon_img = Icon_img_bytes,
                Description = iformcollection["Description"]
            };

            if (ModelState.IsValid)
            {
                await mouseManager.CreateAsync(mouse);
                return RedirectToAction(nameof(Index));
            }
            return View(mouse);
        }

        // GET: Mouses/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mouse = await mouseManager.ReadAsync((int)id, true);
            if (mouse == null)
            {
                return NotFound();
            }
            return View(mouse);
        }

        // POST: Mouses/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IFormCollection iformcollection, IFormFile Icon_img)
        {
            if (!await MouseExists(id))
            {
                return NotFound();
            }

            byte[] Icon_img_bytes = Array.Empty<byte>();
            if (Icon_img != null && Icon_img.Length > 0)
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
            else
            {
                Icon_img_bytes = (await mouseManager.ReadAsync(id)).Icon_img;
            }

            Mouse mouse = new Mouse
            {
                Id = id,
                Buttons = int.Parse(iformcollection["Buttons"]),
                DPI = int.Parse(iformcollection["DPI"]),
                Brand = iformcollection["Brand"],
                Model = iformcollection["Model"],
                Price = decimal.Parse(iformcollection["Price"]),
                Icon_img = Icon_img_bytes,
                Description = iformcollection["Description"]
            };

            if (ModelState.IsValid)
            {
                try
                {
                    await mouseManager.UpdateAsync(mouse);
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await MouseExists(mouse.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(mouse);
        }
        

        // GET: Mouses/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mouse = await mouseManager.ReadAsync((int)id);
            if (mouse == null)
            {
                return NotFound();
            }

            return View(mouse);
        }

        // POST: Mice/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await mouseManager.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> MouseExists(int id)
        {
            return await mouseManager.ReadAsync(id) != null;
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
                Product mouse = await mouseManager.ReadAsync(id);
                Order order = new Order(mouse, 1, mouse.Price, OrderStatus.NotConfirmed, user);
                cart.Orders.Add(order);
                cart.Price += order.Price;
                await cartManager.UpdateAsync(cart);
            }


            return RedirectToAction("Details", "Carts");
        }

        public async Task<IActionResult> Search(string search)
        {
            search = search.ToLower();
            var products = await mouseManager.ReadAllAsync();
            List<Mouse> result = new List<Mouse>();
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


        public async Task<IActionResult> Filter(int? minButtons, int? maxButtons, int? minDPI, int? maxDPI)
        {
            var products = await mouseManager.ReadAllAsync(); 
            List<Mouse> result = new List<Mouse>();

            foreach (var product in products)
            {
                if (minButtons.HasValue && product.Buttons < minButtons.Value)
                    continue;
                if (maxButtons.HasValue && product.Buttons > maxButtons.Value)
                    continue;

                if (minDPI.HasValue && product.DPI < minDPI.Value)
                    continue;
                if (maxDPI.HasValue && product.DPI > maxDPI.Value)
                    continue;

                result.Add(product);
            }

            ViewData["MinButtons"] = minButtons;
            ViewData["MaxButtons"] = maxButtons;
            ViewData["MinDPI"] = minDPI;
            ViewData["MaxDPI"] = maxDPI;

            return View("Index", result);
        }



        public async Task<IActionResult> AdminPanel()
        {
            return View(await mouseManager.ReadAllAsync());
        }
    }
}
