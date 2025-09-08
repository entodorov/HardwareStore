using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using DataLayer;
using BusinessLayer;
using ServiceLayer;
using Microsoft.AspNetCore.Identity.UI.Services;
using ServiceLayer.ProductManager;
using DataLayer.ProductContext;
namespace MVCPresentationLayer
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("DBContextConnection") ?? throw new InvalidOperationException("Connection string 'DBContextConnection' not found.");

            builder.Services.AddDbContext<HardwareDBContext>(options => options.UseSqlServer(connectionString));
            builder.Services.AddRazorPages();
            
            builder.Services.AddIdentity<User,IdentityRole>(io =>
            {
                io.Password.RequiredLength = 5;
                io.Password.RequireNonAlphanumeric = false;
                io.Password.RequiredUniqueChars = 0;
                io.Password.RequireUppercase = false;
                io.Password.RequireDigit = false;

                io.User.RequireUniqueEmail = false;

                io.SignIn.RequireConfirmedEmail = false;

                io.Lockout.MaxFailedAccessAttempts = 3;
            }
            )
                .AddEntityFrameworkStores<HardwareDBContext>()
                .AddDefaultTokenProviders();


            builder.Services.AddScoped<IEmailSender, EmailSenderManager>();

            builder.Services.AddScoped<IdentityManager, IdentityManager>();
            builder.Services.AddScoped<IdentityContext, IdentityContext>();

            
            

            builder.Services.AddScoped<OrderManager, OrderManager>();
            builder.Services.AddScoped<OrderContext, OrderContext>();

            builder.Services.AddScoped<TransactionManager, TransactionManager>();
            builder.Services.AddScoped<TransactionContext, TransactionContext>();

            builder.Services.AddScoped<CartManager, CartManager>();
            builder.Services.AddScoped<CartContext, CartContext>();

            
            builder.Services.AddScoped<CPUManager, CPUManager>();
            builder.Services.AddScoped<CPUContext, CPUContext>();

            builder.Services.AddScoped<GPUManager, GPUManager>();
            builder.Services.AddScoped<GPUContext, GPUContext>();

            builder.Services.AddScoped<MotherboardManager, MotherboardManager>();
            builder.Services.AddScoped<MotherboardContext, MotherboardContext>();

            builder.Services.AddScoped<StorageManager, StorageManager>();
            builder.Services.AddScoped<StorageContext, StorageContext>();

            builder.Services.AddScoped<PowerSupplyManager, PowerSupplyManager>();
            builder.Services.AddScoped<PowerSupplyContext, PowerSupplyContext>();

            builder.Services.AddScoped<RAMManager, RAMManager>();
            builder.Services.AddScoped<RAMContext, RAMContext>();

            builder.Services.AddScoped<CaseManager, CaseManager>();
            builder.Services.AddScoped<CaseContext, CaseContext>();

            builder.Services.AddScoped<MouseManager, MouseManager>();
            builder.Services.AddScoped<MouseContext, MouseContext>();

            builder.Services.AddScoped<HeadphonesManager, HeadphonesManager>();
            builder.Services.AddScoped<HeadphonesContext, HeadphonesContext>();

            builder.Services.AddScoped<KeyboardManager, KeyboardManager>();
            builder.Services.AddScoped<KeyboardContext, KeyboardContext>();


            
            builder.Services.AddControllersWithViews();


            builder.Services.ConfigureApplicationCookie(options =>
            {
                // Cookie settings
                options.Cookie.HttpOnly = true;
                options.ExpireTimeSpan = TimeSpan.FromMinutes(5);

                options.LoginPath = "/Identity/Account/Login";
                options.AccessDeniedPath = "/Identity/Account/AccessDenied";
                options.SlidingExpiration = true;
            });



            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.MapRazorPages();
            app.UseRouting();

            app.UseAuthorization();
            app.UseAuthentication();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
