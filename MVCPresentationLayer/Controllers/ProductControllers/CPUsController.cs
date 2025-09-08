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
using BusinessLayer;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using BusinessLayer.Enums;
using Microsoft.CodeAnalysis.Elfie.Diagnostics;
using Microsoft.Extensions.Configuration.EnvironmentVariables;

namespace MVCPresentationLayer.Controllers.ProductControllers
{
    public class CPUsController : Controller
    {
        
        private CPUManager cpuManger;
        private IdentityManager identityManager;
        private OrderManager orderManager;
        private CartManager cartManager;



        public CPUsController( CPUManager cPUManager, IdentityManager identityManager, OrderManager orderManager, CartManager cartManager)
        {
           
            cpuManger = cPUManager;
            this.identityManager = identityManager;
            this.orderManager = orderManager;
            this.cartManager = cartManager;
        }

        // GET: CPUs
        public async Task<IActionResult> Index()
        {
            LoadNavigationalProperties();
            return View(await cpuManger.ReadAllAsync(true));
        }

        // GET: CPUs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cpu = await cpuManger.ReadAsync((int)id, true);
            if (cpu == null)
            {
                return NotFound();
            }

            return View(cpu);
        }



        // GET: CPUs/Create
        public IActionResult Create()
        {
            LoadNavigationalProperties();
            return View();
        }

        // POST: CPUs/Create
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
            SocketType socket = SocketType.AM3;
            if (Enum.TryParse(iformcollection["Socket"], out SocketType parsedSocket))
            {
                socket = parsedSocket;
            }

            CPU cpu = new CPU(double.Parse(iformcollection["Speed"].ToString().Replace(".", ",")), double.Parse(iformcollection["BoostSpeed"].ToString().Replace(".", ",")), int.Parse(iformcollection["Cores"]), int.Parse(iformcollection["Threats"]), iformcollection["Brand"], iformcollection["Model"], decimal.Parse(iformcollection["Price"]), Icon_img_bytes, socket, iformcollection["Description"]);





            if (ModelState.IsValid)
            {
                await cpuManger.CreateAsync(cpu);
                return RedirectToAction(nameof(Index));
            }
            return View(cpu);
        }

        // GET: CPUs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cPU = await cpuManger.ReadAsync((int)id, true);
            if (cPU == null)
            {
                return NotFound();
            }
            LoadNavigationalProperties();
            return View(cPU);
        }

        // POST: CPUs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, IFormCollection iformcollection, IFormFile Icon_img)
        {
            bool useNavigationalProperties = false;

            byte[] Icon_img_bytes = Array.Empty<byte>();
            if(Icon_img == null)
            {
                Icon_img_bytes = (await cpuManger.ReadAsync(id)).Icon_img;
            }
            else if (Icon_img.Length > 0)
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
            SocketType socket = SocketType.AM3;
            if (Enum.TryParse(iformcollection["Socket"], out SocketType parsedSocket))
            {
                socket = parsedSocket;
            }
            var a = double.Parse(iformcollection["Speed"].ToString().Replace(".", ","));
            var b = double.Parse(iformcollection["BoostSpeed"].ToString().Replace(".", ","));
            var c = decimal.Parse(iformcollection["Price"]);

            CPU cpu = new CPU(double.Parse(iformcollection["Speed"].ToString().Replace(".", ",")), double.Parse(iformcollection["BoostSpeed"].ToString().Replace(".", ",")), int.Parse(iformcollection["Cores"]), int.Parse(iformcollection["Threats"]), iformcollection["Brand"], iformcollection["Model"], decimal.Parse(iformcollection["Price"]), Icon_img_bytes, socket, iformcollection["Description"]);
            cpu.Id = id;    




            if (id != cpu.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await cpuManger.UpdateAsync(cpu,useNavigationalProperties);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await CPUExists(cpu.Id))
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
            return View(cpu);
        }

        // GET: CPUs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cPU = await cpuManger.ReadAsync((int)id);
            if (cPU == null)
            {
                return NotFound();
            }

            return View(cPU);
        }

        // POST: CPUs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {

            await cpuManger.DeleteAsync(id);
            return RedirectToAction(nameof(AdminPanel));
        }

        private async Task<bool> CPUExists(int id)
        {
            return await cpuManger.ReadAsync(id) is not null;
        }



        public async Task<IActionResult> AddToCart(int id)
        {
            User user = await identityManager.ReadAsync(User.FindFirstValue(ClaimTypes.NameIdentifier), true);

            if(user == null)
            {
                return RedirectToPage("/Account/Login", new { Area = "Identity" });
            }

            Cart cart = await cartManager.ReadAsync(user.Cart.Id,true); 
            List<Order> saved = cart.Orders;
            if(saved.FirstOrDefault(x=>x.Product.Id == id) == null)
            {
                Product cpu = await cpuManger.ReadAsync(id);
                Order order = new Order(cpu, 1, cpu.Price, OrderStatus.NotConfirmed, user);
                cart.Orders.Add(order);
                cart.Price += order.Price;
                await cartManager.UpdateAsync(cart);
            }
            
                
            return RedirectToAction("Details", "Carts");
        }


        private void LoadNavigationalProperties()
        {

            var SocketTypeSelectList = Enum.GetValues(typeof(SocketType))
                                .Cast<SocketType>()
                                .Select(s => new SelectListItem
                                {
                                    Text = s.ToString(),
                                    Value = ((int)s).ToString() 
                                });
            ViewData["SocketTypes"] = new SelectList(SocketTypeSelectList, "Value", "Text");

        }

        
        public async Task<IActionResult> Search(string search)
        {
            search = search.ToLower();
            var products = await cpuManger.ReadAllAsync();
            List<CPU> result = new List<CPU>();
            foreach (var product in products)
            {
                string productname = product.Brand + product.Model;
                productname = productname.ToLower();    

                if(productname.Contains(search))
                {
                    result.Add(product);
                }
            }
            LoadNavigationalProperties();
            ViewData["IsSearch"] = true;

            return View("Index", result);

        }

        public async Task<IActionResult> Filter(double? minSpeed,double? maxSpeed, int? minCores , int? maxCores , int? minThreads, int? maxThreads , string socketType)
        {
            var products = await cpuManger.ReadAllAsync();
            List<CPU> result = new List<CPU>();
            foreach (var product in products)
            {
                if (minSpeed.HasValue && product.Speed < minSpeed) continue;
                if(maxSpeed.HasValue && product.Speed > maxSpeed) continue;
                if (minCores.HasValue && product.Cores < minCores) continue;
                if (maxCores.HasValue && product.Cores > maxCores) continue;
                if( minThreads.HasValue &&  product.Threats < minThreads) continue;
                if (maxThreads.HasValue  && product.Threats > maxThreads) continue;
                if(socketType != "All")
                {
                    SocketType socket = SocketType.AM3;
                    if (Enum.TryParse(socketType, out SocketType parsedSocket))
                    {
                        socket = parsedSocket;
                    }
                    if (socket != product.SocketType) continue;
                }
                result.Add(product);
                
            }
            LoadNavigationalProperties();
            ViewData["MinSpeed"] = minSpeed.ToString().Replace(",",".");
            ViewData["MaxSpeed"] = maxSpeed.ToString().Replace(",", ".");
            ViewData["MinCores"] = minCores;
            ViewData["MaxCores"] = maxCores;
            ViewData["MinThreads"] = minThreads;
            ViewData["MaxThreads"] = maxThreads;
            ViewData["SocketType"] = socketType;
            return View("Index", result);
        }

        public async Task<IActionResult> AdminPanel()
        {
            return View(await cpuManger.ReadAllAsync());
        }

    }
}
