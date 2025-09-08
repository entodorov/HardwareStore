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
using Microsoft.IdentityModel.Tokens;

namespace MVCPresentationLayer.Controllers.ProductControllers
{
    public class PowerSupplysController : Controller
    {
        private PowerSupplyManager powerSupplyManager;
        private IdentityManager identityManager;
        private OrderManager orderManager;
        private CartManager cartManager;

        public PowerSupplysController(PowerSupplyManager powerSupplyManager, IdentityManager identityManager, OrderManager orderManager, CartManager cartManager)
        {
            this.powerSupplyManager = powerSupplyManager;
            this.identityManager = identityManager;
            this.orderManager = orderManager;
            this.cartManager = cartManager;
        }

        // GET: PowerSupplies
        public async Task<IActionResult> Index()
        {

            LoadNavigationalProperties();
            return View(await powerSupplyManager.ReadAllAsync(true));
        }

        // GET: PowerSupplies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var powerSupply = await powerSupplyManager.ReadAsync((int)id, true);
            if (powerSupply == null)
            {
                return NotFound();
            }

            return View(powerSupply);
        }

        // GET: PowerSupplies/Create
        public IActionResult Create()
        {
            LoadNavigationalProperties();
            return View();
        }

        // POST: PowerSupplies/Create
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

            PowerSupply powerSupply = new PowerSupply(
                int.Parse(iformcollection["Power"]),
                Enum.Parse<PSUEfficiencyRating>(iformcollection["EfficiencyRating"]),
                Enum.Parse<PSUFormFactor>(iformcollection["FormFactor"]),
                
                iformcollection["Brand"],
                iformcollection["Model"],
                decimal.Parse(iformcollection["Price"]),
                Icon_img_bytes,
                iformcollection["Description"]
            );

            if (ModelState.IsValid)
            {
                await powerSupplyManager.CreateAsync(powerSupply);
                return RedirectToAction(nameof(Index));
            }

            return View(powerSupply);
        }

        // GET: PowerSupplies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var powerSupply = await powerSupplyManager.ReadAsync((int)id, true);
            if (powerSupply == null)
            {
                return NotFound();
            }
            LoadNavigationalProperties();
            return View(powerSupply);
        }

        // POST: PowerSupplies/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IFormCollection iformcollection, IFormFile Icon_img)
        {
            if (!await PowerSupplyExists(id))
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

            PowerSupply powerSupply = new PowerSupply(
                int.Parse(iformcollection["Power"]),
                Enum.Parse<PSUEfficiencyRating>(iformcollection["EfficiencyRating"]),
                Enum.Parse<PSUFormFactor>(iformcollection["FormFactor"]),
                
                iformcollection["Brand"],
                iformcollection["Model"],
                decimal.Parse(iformcollection["Price"]),
                Icon_img_bytes,
                iformcollection["Description"]
            );
            powerSupply.Id = id;

            if (ModelState.IsValid)
            {
                try
                {
                    await powerSupplyManager.UpdateAsync(powerSupply);
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    throw;
                }
            }

            return View(powerSupply);
        }

        // GET: PowerSupplies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var powerSupply = await powerSupplyManager.ReadAsync((int)id);
            if (powerSupply == null)
            {
                return NotFound();
            }
            
            return View(powerSupply);
        }

        // POST: PowerSupplies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await powerSupplyManager.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> PowerSupplyExists(int id)
        {
            return await powerSupplyManager.ReadAsync(id) is not null;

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
                Product psu = await powerSupplyManager.ReadAsync(id);
                Order order = new Order(psu, 1, psu.Price, OrderStatus.NotConfirmed, user);
                cart.Orders.Add(order);
                cart.Price += order.Price;
                await cartManager.UpdateAsync(cart);
            }


            return RedirectToAction("Details", "Carts");
        }

        public async Task<IActionResult> Search(string search)
        {
            search = search.ToLower();
            var products = await powerSupplyManager.ReadAllAsync();
            List<PowerSupply> result = new List<PowerSupply>();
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

        public async Task<IActionResult> Filter(int? minPower, string efficiencyRating, string formFactor)
        {
            var products = await powerSupplyManager.ReadAllAsync(); 
            List<PowerSupply> result = new List<PowerSupply>();

            foreach (var product in products)
            {
                if (minPower.HasValue && product.Power < minPower.Value)
                    continue;

                if ((!string.IsNullOrEmpty(efficiencyRating)) && efficiencyRating != "All")
                {
                    if (!Enum.TryParse(efficiencyRating, out PSUEfficiencyRating parsedefficiencyRating))
                    {
                        continue;
                    }

                    if (product.EfficiencyRating != parsedefficiencyRating)
                        continue;
                }
                    

                if (!string.IsNullOrEmpty(formFactor) && formFactor != "All")
                {
                    if (!Enum.TryParse(formFactor, out PSUFormFactor parsedFormFactor))
                    {
                        continue;
                    }

                    if (product.FormFactor != parsedFormFactor)
                        continue;
                }

                result.Add(product);
            }

            LoadNavigationalProperties();
            ViewData["MinPower"] = minPower;
            ViewData["EfficiencyRating"] = efficiencyRating;
            ViewData["FormFactor"] = formFactor;
            return View("Index", result);
        }

        private void LoadNavigationalProperties()
        {
            var FormFactorSelectList = Enum.GetValues(typeof(PSUFormFactor))
                                   .Cast<PSUFormFactor>()
                                   .Select(ff => new SelectListItem
                                   {
                                       Text = ff.ToString(),
                                       Value = ((int)ff).ToString() 
                                   });
            ViewData["FormFactors"] = new SelectList(FormFactorSelectList, "Value", "Text");
            var EfficiencyRatingSelectList = Enum.GetValues(typeof(PSUEfficiencyRating))
                                   .Cast<PSUEfficiencyRating>()
                                   .Select(ff => new SelectListItem
                                   {
                                       Text = ff.ToString(),
                                       Value = ((int)ff).ToString() 
                                   });
            ViewData["EfficiencyRatings"] = new SelectList(EfficiencyRatingSelectList, "Value", "Text");
        }

        public async Task<IActionResult> AdminPanel()
        {
            return View(await powerSupplyManager.ReadAllAsync());
        }

    }
}
