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
using MVCPresentationLayer.Models;

namespace MVCPresentationLayer.Controllers.ProductControllers
{
    public class KeyboardsController : Controller
    {
        private KeyboardManager keyboardManager;
        private IdentityManager identityManager;
        private OrderManager orderManager;
        private CartManager cartManager;

        public KeyboardsController(KeyboardManager keyboardManager, IdentityManager identityManager, OrderManager orderManager, CartManager cartManager)
        {
            this.keyboardManager = keyboardManager;
            this.identityManager = identityManager;
            this.orderManager = orderManager;
            this.cartManager = cartManager;
        }

        // GET: Keyboards
        public async Task<IActionResult> Index()
        {
            LoadNavigationalProperties();
            return View(await keyboardManager.ReadAllAsync(true));
        }

        // GET: Keyboards/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var keyboard = await keyboardManager.ReadAsync((int)id, true);
            if (keyboard == null)
            {
                return NotFound();
            }

            return View(keyboard);
        }

        // GET: Keyboards/Create
        public IActionResult Create()
        {
            LoadNavigationalProperties(); 
            return View();
        }

        // POST: Keyboards/Create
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

            Keyboard keyboard = new Keyboard
            {
                KeyboardType = Enum.Parse<KeyboardType>(iformcollection["KeyboardType"]),
                SwitchType = iformcollection["SwitchType"],
                Brand = iformcollection["Brand"],
                Model = iformcollection["Model"],
                Price = decimal.Parse(iformcollection["Price"]),
                Icon_img = Icon_img_bytes,
                Description = iformcollection["Description"]
            };

            if (ModelState.IsValid)
            {
                await keyboardManager.CreateAsync(keyboard);
                return RedirectToAction(nameof(Index));
            }
            
            return View(keyboard);
        }


        // GET: Keyboards/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var keyboard = await keyboardManager.ReadAsync((int)id, true);
            if (keyboard == null)
            {
                return NotFound();
            }
            LoadNavigationalProperties();
            return View(keyboard);
        }

        // POST: Keyboards/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IFormCollection iformcollection, IFormFile Icon_img)
        {
            if (!await KeyboardExists(id))
            {
                return NotFound();
            }

            byte[] Icon_img_bytes = (await keyboardManager.ReadAsync(id)).Icon_img;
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
            

            Keyboard keyboard = new Keyboard
            {
                Id = id,
                KeyboardType = Enum.Parse<KeyboardType>(iformcollection["KeyboardType"]),
                SwitchType = iformcollection["SwitchType"],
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
                    await keyboardManager.UpdateAsync(keyboard);
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await KeyboardExists(keyboard.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            
            return View(keyboard);
        }

        // GET: Keyboards/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var keyboard = await keyboardManager.ReadAsync((int)id);
            if (keyboard == null)
            {
                return NotFound();
            }

            return View(keyboard);
        }

        // POST: Keyboards/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await keyboardManager.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> KeyboardExists(int id)
        {
            return await keyboardManager.ReadAsync(id) != null;
        }

        private void LoadNavigationalProperties()
        {
            var KeyboardTypeSelectList = Enum.GetValues(typeof(KeyboardType))
                                .Cast<KeyboardType>()
                                .Select(s => new SelectListItem
                                {
                                    Text = s.ToString(),
                                    Value = ((int)s).ToString() 
                                                                
                                });
            ViewData["KeyboardTypes"] = new SelectList(KeyboardTypeSelectList, "Value", "Text");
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
                Product keyboard = await keyboardManager.ReadAsync(id);
                Order order = new Order(keyboard, 1, keyboard.Price, OrderStatus.NotConfirmed, user);
                cart.Orders.Add(order);
                cart.Price += order.Price;
                await cartManager.UpdateAsync(cart);
            }


            return RedirectToAction("Details", "Carts");
        }

        public async Task<IActionResult> Search(string search)
        {
            search = search.ToLower();
            var products = await keyboardManager.ReadAllAsync();
            List<Keyboard> result = new List<Keyboard>();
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

        public async Task<IActionResult> Filter(string keyboardType, string switchType)
        {
            var products = await keyboardManager.ReadAllAsync(); 
            List<Keyboard> result = new List<Keyboard>();

            foreach (var product in products)
            {
                if (!string.IsNullOrEmpty(keyboardType))
                {
                    if (keyboardType != "All")
                    {
                       
                        if (!Enum.TryParse(keyboardType, out KeyboardType parsedType))
                        {
                            continue; 
                        }
                        if (product.KeyboardType != parsedType)
                            continue;
                    }
                }
               
                if (!string.IsNullOrEmpty(switchType) && !product.SwitchType.ToLower().Contains(switchType.ToLower()))
                    continue;

                result.Add(product);
            }

            
            LoadNavigationalProperties();
            var KeyboardTypeSelectList = Enum.GetValues(typeof(KeyboardType))
                                .Cast<KeyboardType>()
                                .Select(s => new SelectListItem
                                {
                                    Text = s.ToString(),
                                    Value = ((int)s).ToString()

                                });
            
            foreach (var type in KeyboardTypeSelectList)
            {
                if(type.Text == keyboardType)
                {
                    keyboardType = type.Value;
                    break;
                }
            }
            ViewData["SelectedKeyboardTypeIndex"] = keyboardType;
            TempData["SwitchType"] = switchType;
            return View("Index", result); 
        }




        public async Task<IActionResult> AdminPanel()
        {
            return View(await keyboardManager.ReadAllAsync());
        }
    }
}
