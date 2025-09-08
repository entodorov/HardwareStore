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
    public class StoragesController : Controller
    {
        private StorageManager storageManager;
        private IdentityManager identityManager;
        private OrderManager orderManager;
        private CartManager cartManager;

        public StoragesController(StorageManager storageManager, IdentityManager identityManager, OrderManager orderManager, CartManager cartManager)
        {
            this.storageManager = storageManager;
            this.identityManager = identityManager;
            this.orderManager = orderManager;
            this.cartManager = cartManager;
        }

        // GET: Storage
        public async Task<IActionResult> Index()
        {
            LoadNavigationalProperties();
            return View(await storageManager.ReadAllAsync(true));
        }

        // GET: Storage/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var storage = await storageManager.ReadAsync((int)id, true);
            if (storage == null)
            {
                return NotFound();
            }

            return View(storage);
        }
        // GET: Storage/Create
        public IActionResult Create()
        {
            LoadNavigationalProperties();
            return View();
        }

        // POST: Storage/Create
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

            Storage storage = new Storage(
                int.Parse(iformcollection["Capacity"]),
                Enum.Parse<StorageType>(iformcollection["StorageType"]),
                Enum.Parse<InterfaceType>(iformcollection["Interface"]),
                int.Parse(iformcollection["ReadSpeed"]),
                int.Parse(iformcollection["WriteSpeed"]),
                iformcollection["Brand"],
                iformcollection["Model"],
                decimal.Parse(iformcollection["Price"]),
                Icon_img_bytes,
                iformcollection["Description"]
            );

            if (ModelState.IsValid)
            {
                await storageManager.CreateAsync(storage);
                return RedirectToAction(nameof(Index));
            }
            
            return View(storage);
        }

        // GET: Storage/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var storage = await storageManager.ReadAsync((int)id, true);
            if (storage == null)
            {
                return NotFound();
            }
            LoadNavigationalProperties();
            return View(storage);
        }

        // POST: Storage/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IFormCollection iformcollection, IFormFile Icon_img)
        {
            if (!await StorageExists(id))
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

            Storage storage = new Storage(
                int.Parse(iformcollection["Capacity"]),
                Enum.Parse<StorageType>(iformcollection["StorageType"]),
                Enum.Parse<InterfaceType>(iformcollection["Interface"]),
                int.Parse(iformcollection["ReadSpeed"]),
                int.Parse(iformcollection["WriteSpeed"]),
                iformcollection["Brand"],
                iformcollection["Model"],
                decimal.Parse(iformcollection["Price"]),
                Icon_img_bytes,
                iformcollection["Description"]
            );
            storage.Id = id;

            if (ModelState.IsValid)
            {
                try
                {
                    await storageManager.UpdateAsync(storage);
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    throw;
                }
            }
            LoadNavigationalProperties();
            return View(storage);
        }

        // GET: Storage/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var storage = await storageManager.ReadAsync((int)id);
            if (storage == null)
            {
                return NotFound();
            }

            return View(storage);
        }

        // POST: Storage/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await storageManager.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> StorageExists(int id)
        {
            return await storageManager.ReadAsync(id) is not null;
        }

        private void LoadNavigationalProperties()
        {
            var storageTypes = Enum.GetValues(typeof(StorageType))
                                   .Cast<StorageType>()
                                   .Select(st => new SelectListItem
                                   {
                                       Text = st.ToString(),
                                       
                                       Value = ((int)st).ToString() 
                                   });

            ViewData["StorageTypes"] = new SelectList(storageTypes, "Value", "Text");

            var interfaceTypes = Enum.GetValues(typeof(InterfaceType))
                                     .Cast<InterfaceType>()
                                     .Select(it => new SelectListItem
                                     {
                                         Text = it.ToString(),
                                         
                                         
                                         Value = ((int)it).ToString() 
                                     });

            ViewData["InterfaceTypes"] = new SelectList(interfaceTypes, "Value", "Text");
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
                Product storage = await storageManager.ReadAsync(id);
                Order order = new Order(storage, 1, storage.Price, OrderStatus.NotConfirmed, user);
                cart.Orders.Add(order);
                cart.Price += order.Price;
                await cartManager.UpdateAsync(cart);
            }


            return RedirectToAction("Details", "Carts");
        }

        public async Task<IActionResult> Search(string search)
        {
            search = search.ToLower();
            var products = await storageManager.ReadAllAsync();
            List<Storage> result = new List<Storage>();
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


        public async Task<IActionResult> Filter(int? minCapacity, int? maxCapacity, string storageType, string interfaceType, int? minReadSpeed, int? minWriteSpeed)
        {
            var products = await storageManager.ReadAllAsync(); 
            List<Storage> result = new List<Storage>();

            foreach (var product in products)
            {
                if (minCapacity.HasValue && product.Capacity < minCapacity.Value)
                    continue;
                if (maxCapacity.HasValue && product.Capacity > maxCapacity.Value)
                    continue;

                if (!string.IsNullOrEmpty(storageType) && storageType != "All")
                {
                    if (!Enum.TryParse(storageType, out StorageType parsedStorageType))
                    {
                        continue;
                    }

                    if (product.StorageType != parsedStorageType)
                        continue;
                }

               
                if (!string.IsNullOrEmpty(interfaceType) && interfaceType != "All")
                {
                    if (!Enum.TryParse(interfaceType, out InterfaceType parsedInterfaceType))
                    {
                        continue; 
                    }

                    if (product.Interface != parsedInterfaceType)
                        continue;
                }

                if (minReadSpeed.HasValue && product.ReadSpeed < minReadSpeed.Value)
                    continue;
                
                if (minWriteSpeed.HasValue && product.WriteSpeed < minWriteSpeed.Value)
                    continue;
                

                result.Add(product);
            }
            LoadNavigationalProperties();
            ViewData["MinCapacity"] = minCapacity;   
            ViewData["MaxCapacity"] = maxCapacity;   
            ViewData["StorageType"] = storageType; 
            ViewData["InterfaceType"] = interfaceType;
            ViewData["MinReadSpeed"] = minReadSpeed; 
            ViewData["MinWriteSpeed"] = minWriteSpeed;
            return View("Index", result); 
        }



        public async Task<IActionResult> AdminPanel()
        {
            return View(await storageManager.ReadAllAsync());
        }
    }
}
