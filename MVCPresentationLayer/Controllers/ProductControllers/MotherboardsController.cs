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
using Microsoft.AspNetCore.Authorization;

namespace MVCPresentationLayer.Controllers.ProductControllers
{
    public class MotherboardsController : Controller
    {
        private MotherboardManager motherboardManager;
        private IdentityManager identityManager;
        private OrderManager orderManager;
        private CartManager cartManager;

        public MotherboardsController(MotherboardManager motherboardManager, IdentityManager identityManager, OrderManager orderManager, CartManager cartManager)
        {
            this.motherboardManager = motherboardManager;
            this.identityManager = identityManager;
            this.orderManager = orderManager;
            this.cartManager = cartManager;
        }

        // GET: Motherboards
        public async Task<IActionResult> Index()
        {
            LoadNavigationalProperties();
            return View(await motherboardManager.ReadAllAsync(true));
        }

        // GET: Motherboards/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var motherboard = await motherboardManager.ReadAsync((int)id, true);
            if (motherboard == null)
            {
                return NotFound();
            }

            return View(motherboard);
        }

        // GET: Motherboards/Create
        public IActionResult Create()
        {
            LoadNavigationalProperties();
            return View();
        }

        // POST: Motherboards/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IFormCollection iformcollection, IFormFile icon_img)
        {
            byte[] icon_img_bytes = Array.Empty<byte>();
            if (icon_img != null && icon_img.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await icon_img.CopyToAsync(memoryStream);
                    if (memoryStream.Length < 2097152) 
                    {
                        icon_img_bytes = memoryStream.ToArray();
                    }
                }
            }

            Motherboard motherboard = new Motherboard(
                Enum.Parse<FormFactor>(iformcollection["FormFactor"]),
                iformcollection["SocketType"],
                iformcollection["Chipset"],
                int.Parse(iformcollection["MemorySlots"]),
                int.Parse(iformcollection["MaxMemory"]),
                iformcollection["ExpansionSlots"],
                iformcollection["Brand"],
                iformcollection["Model"],
                decimal.Parse(iformcollection["Price"]),
                icon_img_bytes,
                iformcollection["Description"]
            );

            if (ModelState.IsValid)
            {
                await motherboardManager.CreateAsync(motherboard);
                return RedirectToAction(nameof(Index));
            }

            
            return View(motherboard);
        }


        // GET: Motherboards/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var motherboard = await motherboardManager.ReadAsync((int)id, true);
            if (motherboard == null)
            {
                return NotFound();
            }
            LoadNavigationalProperties();
            return View(motherboard);
        }

        // POST: Motherboards/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IFormCollection iformcollection, IFormFile icon_img)
        {
            bool useNavigationalProperties = false;
            byte[] icon_img_bytes = Array.Empty<byte>();
            if (icon_img != null && icon_img.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await icon_img.CopyToAsync(memoryStream);
                    if (memoryStream.Length < 2097152) 
                    {
                        useNavigationalProperties = true;
                        icon_img_bytes = memoryStream.ToArray();
                    }
                }
            }

            Motherboard motherboard = new Motherboard(
                Enum.Parse<FormFactor>(iformcollection["FormFactor"]),
                iformcollection["SocketType"],
                iformcollection["Chipset"],
                int.Parse(iformcollection["MemorySlots"]),
                int.Parse(iformcollection["MaxMemory"]),
                iformcollection["ExpansionSlots"],
                iformcollection["Brand"],
                iformcollection["Model"],
                decimal.Parse(iformcollection["Price"]),
                icon_img_bytes,
                iformcollection["Description"]
            );
            motherboard.Id = id;

            if (ModelState.IsValid)
            {
                try
                {
                    await motherboardManager.UpdateAsync(motherboard,useNavigationalProperties);
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await MotherboardExists(motherboard.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            LoadNavigationalProperties(); 
            return View(motherboard);
        }

        // GET: Motherboards/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var motherboard = await motherboardManager.ReadAsync((int)id);
            if (motherboard == null)
            {
                return NotFound();
            }

            return View(motherboard);
        }

        // POST: Motherboards/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await motherboardManager.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> MotherboardExists(int id)
        {
            return await motherboardManager.ReadAsync(id) is not null;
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
                Product motherboard = await motherboardManager.ReadAsync(id);
                Order order = new Order(motherboard, 1, motherboard.Price, OrderStatus.NotConfirmed, user);
                cart.Orders.Add(order);
                cart.Price += order.Price;
                await cartManager.UpdateAsync(cart);
            }


            return RedirectToAction("Details", "Carts");
        }

        private void LoadNavigationalProperties()
        {
            var formFactorSelectList = Enum.GetValues(typeof(FormFactor))
                                .Cast<FormFactor>()
                                .Select(ff => new SelectListItem
                                {
                                    Text = ff.ToString(),
                                    Value = ((int)ff).ToString() 
                                });
            ViewData["FormFactors"] = new SelectList(formFactorSelectList, "Value", "Text");
        }

        public async Task<IActionResult> Search(string search)
        {
            search = search.ToLower();
            var products = await motherboardManager.ReadAllAsync();
            List<Motherboard> result = new List<Motherboard>();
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

        public async Task<IActionResult> Filter(string formFactor, string socketType, string chipset, int? memorySlots, int? minMemory)
        {
            var products = await motherboardManager.ReadAllAsync();
            List<Motherboard> result = new List<Motherboard>();

            foreach (var product in products)
            {
                if (!string.IsNullOrEmpty(formFactor) && formFactor != "All")
                {
                    if (!Enum.TryParse(formFactor, out FormFactor parsedFormFactor))
                    {
                        parsedFormFactor = FormFactor.ATX; 
                    }

                    if (product.FormFactor != parsedFormFactor)
                        continue;
                }

                if (!string.IsNullOrEmpty(socketType))
                {
                    if (!product.SocketType.ToLower().Contains(socketType.ToLower()))
                        continue;
                }

                if (!string.IsNullOrEmpty(chipset))
                {
                    if (!product.Chipset.ToLower().Contains(chipset.ToLower()))
                        continue;
                }

                if (memorySlots.HasValue)
                {
                    if (product.MemorySlots < memorySlots.Value)
                        continue;
                }

                if (minMemory.HasValue)
                {
                    if (product.MaxMemory < minMemory.Value)
                        continue;
                }

                

                result.Add(product);
            }

            LoadNavigationalProperties();
            ViewData["FormFactor"] = formFactor;
            ViewData["SocketType"] = socketType;
            ViewData["Chipset"] = chipset;
            ViewData["MemorySlots"] = memorySlots;
            ViewData["MinMemory"] = minMemory;
            return View("Index", result);
        }



        public async Task<IActionResult> AdminPanel()
        {
            return View(await motherboardManager.ReadAllAsync());
        }
    }
}
