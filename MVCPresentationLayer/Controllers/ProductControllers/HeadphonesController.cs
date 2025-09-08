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
    public class HeadphonesController : Controller
    {
        private HeadphonesManager headphonesManager;
        private IdentityManager identityManager;
        private OrderManager orderManager;
        private CartManager cartManager;

        public HeadphonesController(HeadphonesManager headphonesManager, IdentityManager identityManager, OrderManager orderManager, CartManager cartManager)
        {
            this.headphonesManager = headphonesManager;
            this.identityManager = identityManager;
            this.orderManager = orderManager;
            this.cartManager = cartManager;
        }

        // GET: Headphones
        public async Task<IActionResult> Index()
        {
            return View(await headphonesManager.ReadAllAsync(true));
        }

        // GET: Headphones/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var headphones = await headphonesManager.ReadAsync((int)id, true);
            if (headphones == null)
            {
                return NotFound();
            }

            return View(headphones);
        }

        // GET: Headphones/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Headphones/Create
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

            Headphones headphones = new Headphones
            (
                iformcollection["HeadphonesType"],
                int.Parse(iformcollection["CableLength"]),
                int.Parse(iformcollection["MaxDB"]),
                iformcollection["Brand"],
                iformcollection["Model"],
                decimal.Parse(iformcollection["Price"]),
                Icon_img_bytes,
                iformcollection["Description"]
            );

            if (ModelState.IsValid)
            {
                await headphonesManager.CreateAsync(headphones);
                return RedirectToAction(nameof(Index));
            }
            return View(headphones);
        }


        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var headphones = await headphonesManager.ReadAsync((int)id, true);
            if (headphones == null)
            {
                return NotFound();
            }
            return View(headphones);
        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IFormCollection iformcollection, IFormFile Icon_img)
        {
            if (!await HeadphonesExists(id))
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
                Icon_img_bytes = (await headphonesManager.ReadAsync(id)).Icon_img;
            }

            Headphones headphones = new Headphones
            (
                
                iformcollection["HeadphonesType"],
                int.Parse(iformcollection["CableLength"]),
                int.Parse(iformcollection["MaxDB"]),
                iformcollection["Brand"],
                iformcollection["Model"],
                decimal.Parse(iformcollection["Price"]),
                Icon_img_bytes,
                iformcollection["Description"]
            );
            headphones.Id = id;

            if (ModelState.IsValid)
            {
                try
                {
                    await headphonesManager.UpdateAsync(headphones);
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    throw;
                }
            }
            return View(headphones);
        }



        // GET: Headphones/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var headphones = await headphonesManager.ReadAsync((int)id);
            if (headphones == null)
            {
                return NotFound();
            }

            return View(headphones);
        }

        // POST: Headphones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await headphonesManager.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> HeadphonesExists(int id)
        {
            return await headphonesManager.ReadAsync(id) != null;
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
                Product headphones = await headphonesManager.ReadAsync(id);
                Order order = new Order(headphones, 1, headphones.Price, OrderStatus.NotConfirmed, user);
                cart.Orders.Add(order);
                cart.Price += order.Price;
                await cartManager.UpdateAsync(cart);
            }


            return RedirectToAction("Details", "Carts");
        }

        public async Task<IActionResult> Search(string search)
        {
            search = search.ToLower();
            var products = await headphonesManager.ReadAllAsync();
            List<Headphones> result = new List<Headphones>();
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

        public async Task<IActionResult> Filter(string headphonesType, int? minCableLength, int? maxCableLength, int? maxDB,int? minDB)
        {
            var products = await headphonesManager.ReadAllAsync(); 
            List<Headphones> result = new List<Headphones>();

            foreach (var product in products)
            {
                if (!string.IsNullOrEmpty(headphonesType) && headphonesType!= "All" && product.HeadphonesType != headphonesType)
                    continue;

                if (minCableLength.HasValue && product.CableLength < minCableLength.Value)
                    continue;
                if (maxCableLength.HasValue && product.CableLength > maxCableLength.Value)
                    continue;
                if (minDB.HasValue && product.MaxDB < minDB.Value)
                    continue;
                if (maxDB.HasValue && product.MaxDB > maxDB.Value)
                    continue;

                result.Add(product);
            }
            
                ViewData["HeadphonesType"] = headphonesType;

                if (minCableLength.HasValue)
                    ViewData["MinCableLength"] = minCableLength;

                if (maxCableLength.HasValue)
                    ViewData["MaxCableLength"] = maxCableLength;

                if (maxDB.HasValue)
                    ViewData["MaxDB"] = maxDB;

                if (minDB.HasValue)
                    ViewData["MinDB"] = minDB;
            

            return View("Index", result); 
        }



        public async Task<IActionResult> AdminPanel()
        {
            return View(await headphonesManager.ReadAllAsync());
        }

    }
}
