using BusinessLayer;
using BusinessLayer.Enums;
using BusinessLayer.Products;
using DataLayer;
using DataLayer.ProductContext;
using NuGet.Protocol;
using ServiceLayer;
using ServiceLayer.ProductManager;

namespace TempConsoleApp
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var dbContext = new HardwareDBContext();

            var cpuContext = new CPUContext(dbContext);
            var cpuManager = new CPUManager(cpuContext);

            var caseContext = new CaseContext(dbContext);
            var caseManager = new CaseManager(caseContext);

            var gpuContext = new GPUContext(dbContext);
            var gpuManager = new GPUManager(gpuContext);

            var headphonesContext = new HeadphonesContext(dbContext);
            var headphonesManager = new HeadphonesManager(headphonesContext);

            var keyboardContext = new KeyboardContext(dbContext);
            var keyboardManager = new KeyboardManager(keyboardContext);

            var motherboardContext = new MotherboardContext(dbContext);
            var motherboardManager = new MotherboardManager(motherboardContext);

            var mouseContext = new MouseContext(dbContext);
            var mouseManager = new MouseManager(mouseContext);

            var powerSupplyContext = new PowerSupplyContext(dbContext);
            var powerSupplyManager = new PowerSupplyManager(powerSupplyContext);

            var ramContext = new RAMContext(dbContext);
            var ramManager = new RAMManager(ramContext);

            var storageContext = new StorageContext(dbContext);
            var storageManager = new StorageManager(storageContext);

            List<CPU> cpus = new List<CPU>
        {
            new CPU(3.6, 4.2, 6, 12, "AMD", "Ryzen 5 3600", 199.99m, await GetImageBytesAsync("AMDRyzen5.png"), SocketType.AM4, "Mid-range desktop CPU with excellent price-to-performance ratio."),
            new CPU(3.8, 4.7, 8, 16, "AMD", "Ryzen 7 3700X", 329.99m, await GetImageBytesAsync("AMDRyzen7.jpg"), SocketType.AM4, "High-performance CPU for gaming and productivity."),
    new CPU(3.5, 5.3, 10, 20, "Intel", "Core i9-10900K", 488.99m, await GetImageBytesAsync("IntelCoreI9.webp"), SocketType.LGA1200, "Top-tier desktop CPU for gaming and professional work."),
    new CPU(2.9, 4.8, 12, 24, "AMD", "Ryzen 9 3900X", 499.99m, await GetImageBytesAsync("AMDRyzen9.webp"), SocketType.AM4, "12-core processor for high-end gaming and content creation."),
    new CPU(3.7, 5.0, 8, 16, "Intel", "Core i7-10700K", 384.99m, await GetImageBytesAsync("IntelCoreI7.webp"), SocketType.LGA1200, "High-performance 8-core CPU for gaming and multitasking."),
    new CPU(3.8, 5.1, 16, 32, "AMD", "Ryzen 9 5950X", 799.99m, await GetImageBytesAsync("AMDRyzen9.webp"), SocketType.AM4, "Flagship 16-core processor for ultimate performance."),
    new CPU(3.6, 5.2, 10, 20, "Intel", "Core i9-10850K", 469.99m, await GetImageBytesAsync("IntelCoreI9.webp"), SocketType.LGA1200, "Deca-core powerhouse for gaming and professional applications."),
    new CPU(3.4, 4.6, 6, 12, "Intel", "Core i5-10600K", 262.99m, await GetImageBytesAsync("IntelCoreI5.jpg"), SocketType.LGA1200, "Mid-range 6-core CPU for mainstream users."),
    new CPU(3.7, 4.3, 8, 16, "AMD", "Ryzen 7 5800X", 449.99m, await GetImageBytesAsync("AMDRyzen7.jpg"), SocketType.AM4, "High-end CPU for gamers and creators."),
    new CPU(3.8, 5.0, 14, 28, "Intel", "Core i9-11900K", 539.99m, await GetImageBytesAsync("IntelCoreI9.webp"), SocketType.LGA1200, "8-core CPU with high single-threaded performance."),
    new CPU(3.5, 4.4, 16, 32, "AMD", "Ryzen Threadripper 2950X", 899.99m, await GetImageBytesAsync("AMDThreadripper.avif"), SocketType.TR4, "High-end desktop processor for professional creators."),
    new CPU(2.7, 4.5, 24, 48, "AMD", "Ryzen Threadripper 3960X", 1399.99m, await GetImageBytesAsync("AMDThreadripper.avif"), SocketType.sTRX4, "Powerhouse CPU for professionals and enthusiasts."),
    new CPU(3.1, 4.3, 18, 36, "Intel", "Core i9-10980XE", 999.99m, await GetImageBytesAsync("IntelCoreI9.webp"), SocketType.LGA1155, "Extreme Edition CPU for creators and enthusiasts."),
    new CPU(3.8, 4.6, 12, 24, "AMD", "Ryzen 9 5900X", 549.99m, await GetImageBytesAsync("AMDRyzen9.webp"), SocketType.AM4, "12-core CPU balancing high performance and efficiency."),
    new CPU(3.7, 5.3, 8, 16, "Intel", "Core i7-11700K", 399.99m, await GetImageBytesAsync("IntelCoreI7.webp"), SocketType.LGA1200, "8-core CPU with improved performance for gaming and productivity.")
        };

            foreach (var cpu in cpus)
            {
                await cpuManager.CreateAsync(cpu); 
                Console.WriteLine($"CPU {cpu.Model} added successfully.");
            }



            List<GPU> gpus = new List<GPU>
{
    new GPU(1.5, "NVIDIA", "GeForce GTX 1650", 4, GPUMemoryType.GDDR6, 159.99m, await GetImageBytesAsync("NVIDIAGTX1650.webp"), "Entry-level gaming GPU."),
    new GPU(1.6, "NVIDIA", "GeForce RTX 2060", 6, GPUMemoryType.GDDR6, 299.99m, await GetImageBytesAsync("NVIDIARTX2060.jpg"), "Mid-range GPU good for modern games."),
    new GPU(1.7, "AMD", "Radeon RX 580", 8, GPUMemoryType.GDDR5, 229.99m, await GetImageBytesAsync("AMDRadeonRX580.jpg"), "Great value for money for 1080p gaming."),
    new GPU(1.8, "NVIDIA", "GeForce RTX 3070", 8, GPUMemoryType.GDDR6, 499.99m, await GetImageBytesAsync("NVIDIARTX3070.webp"), "High performance for gaming and creators."),
    new GPU(1.9, "AMD", "Radeon RX 6900 XT", 16, GPUMemoryType.GDDR6, 999.99m, await GetImageBytesAsync("AMDRadeonRX6900XT.jpg"), "Top-tier GPU for enthusiast gaming."),
    
};

            foreach (var gpu in gpus)
            {
                await gpuManager.CreateAsync(gpu); 
                Console.WriteLine($"GPU {gpu.Model} added successfully.");
            }



            List<Case> cases = new List<Case>
    {
        new Case(FormFactor.ATX, "500mm x 210mm x 480mm", "7", 2, "Corsair", "4000D Airflow", 94.99m, await GetImageBytesAsync("Corsair4000D.jpg"), "Mid-tower case with high airflow."),
        new Case(FormFactor.MicroATX, "390mm x 217mm x 378mm", "4", 1, "Cooler Master", "MasterBox Q300L", 49.99m, await GetImageBytesAsync("CoolerMasterQ300L.webp"), "Compact case with transparent side panel."),
        new Case(   FormFactor.MiniITX, "250mm x 210mm x 374mm", "2", 0, "NZXT", "H210", 79.99m, await GetImageBytesAsync("NZXTH210.jpg"), "Small form factor with clean design."),
        new Case(FormFactor.ATX, "450mm x 200mm x 450mm", "7", 3, "Phanteks", "Eclipse P300A", 59.99m, await GetImageBytesAsync("PhanteksEclipseP300A.jpg"), "Budget-friendly with tempered glass side panel."),
        new Case(       FormFactor.ATX, "513mm x 233mm x 466mm", "8", 4, "Fractal Design", "Meshify C", 89.99m, await GetImageBytesAsync("FractalDesignMeshifyC.jpg"), "Mid-tower with mesh front panel for optimal cooling.")
        
    };

            foreach (var caseItem in cases)
            {
                await caseManager.CreateAsync(caseItem);
                Console.WriteLine($"Case {caseItem.Model} added successfully.");
            }



            List<Headphones> headphoneList = new List<Headphones>
    {
        new Headphones("Over-Ear", 3, 95, "Sony", "WH-1000XM4", 348.00m, await GetImageBytesAsync("SonyWH1000XM4.jpg"), "Industry-leading noise canceling."),
        new Headphones("In-Ear", 0, 90, "Bose", "QuietComfort Earbuds", 279.00m, await GetImageBytesAsync("BoseQuietComfortEarbuds.jpg"), "Noise cancelling earbuds."),
        new Headphones("On-Ear", 2, 93, "Beats", "Beats Solo3", 199.95m, await GetImageBytesAsync("BeatsSolo3.jpg"), "Wireless on-ear headphones."),
        new Headphones("Over-Ear", 3, 100, "Sennheiser", "HD 560S", 199.95m, await GetImageBytesAsync("SennheiserHD560S.webp"), "Natural and accurate reference sound."),
        new Headphones("In-Ear", 0, 85, "Jabra", "Elite 75t", 149.99m, await GetImageBytesAsync("JabraElite75t.jpeg"), "Compact true wireless earbuds.")
       
    };



            foreach (var headphones in headphoneList)
            {
                await headphonesManager.CreateAsync(headphones);
                Console.WriteLine($"Headphones {headphones.Model} added successfully.");
            }




            List<Keyboard> keyboards = new List<Keyboard>
    {
        new Keyboard(KeyboardType.Mechanical, "Cherry MX Red", "Corsair", "K95 RGB Platinum", 199.99m, await GetImageBytesAsync("CorsairK95RGB.jpg"), "Flagship performance with dynamic backlighting."),
        new Keyboard(KeyboardType.Membrane, "Rubber Dome", "Logitech", "K120", 14.99m, await GetImageBytesAsync("LogitechK120.jpg"), "Reliable and durable design for everyday use."),
        new Keyboard(KeyboardType.Mechanical, "Romer-G", "Logitech", "G513", 129.99m, await GetImageBytesAsync("LogitechG513.png"), "Premium tactile experience for gamers."),
        new Keyboard(KeyboardType.Mechanical, "Razer Green", "Razer", "BlackWidow Elite", 169.99m, await GetImageBytesAsync("RazerBlackWidowElite.jpg"), "Iconic keyboard with a tactile click."),
        new Keyboard(KeyboardType.Mechanical, "Cherry MX Brown", "Ducky", "One 2 Mini", 99.99m, await GetImageBytesAsync("DuckyOne2Mini.webp"), "Compact and portable 60% keyboard.")
        
    };

            foreach (var keyboard in keyboards)
            {
                await keyboardManager.CreateAsync(keyboard);
                Console.WriteLine($"Keyboard {keyboard.Model} added successfully.");
            }

            List<Motherboard> motherboardList = new List<Motherboard>
            {
                new Motherboard(FormFactor.ATX, "LGA1200", "Z490", 4, 128, "PCIe x16, PCIe x1", "Asus", "ROG Strix Z490-E Gaming", 299.99m, await GetImageBytesAsync("ROGStrixZ490EGaming.png"), "ATX motherboard with Aura Sync RGB lighting."),
                new Motherboard(FormFactor.MicroATX, "LGA1151", "B360", 2, 64, "PCIe x16, PCIe x1", "Gigabyte", "B360M DS3H", 74.99m, await GetImageBytesAsync("B360MDS3H.jpg"), "Micro ATX motherboard with hybrid digital PWM."),
                new Motherboard(FormFactor.ATX, "AM4", "B550", 2, 64, "PCIe 4.0 x16, PCIe 3.0 x4", "MSI", "MAG B550I Gaming Edge WiFi", 179.99m, await GetImageBytesAsync("MAGB550IGamingEdgeWiFi.jpg"), "Mini ITX motherboard with WiFi 6 support."),
                new Motherboard(FormFactor.EATX, "LGA2066", "X299", 8, 256, "PCIe x16, PCIe x8, PCIe x4", "ASRock", "X299 Taichi CLX", 549.99m, await GetImageBytesAsync("X299TaichiCLX.jpg"), "Extended ATX motherboard with 10Gb/s LAN."),
                new Motherboard(FormFactor.MicroATX, "AM4", "A320", 2, 64, "PCIe 3.0 x16", "ASUS", "Prime A320M-K", 64.99m, await GetImageBytesAsync("PrimeA320MK.webp"), "Micro ATX motherboard with DDR4 support.")
                
            };

            foreach (var motherboard in motherboardList)
            {
                await motherboardManager.CreateAsync(motherboard);
                Console.WriteLine($"Motherboard {motherboard.Model} added successfully.");
            }

            List<Mouse> mouseList = new List<Mouse>
            {
                new Mouse(6, 16000, "Logitech", "G502 HERO", 79.99m, await GetImageBytesAsync("G502HERO.webp"), "High-performance gaming mouse with customizable weights."),
                new Mouse(7, 12000, "Razer", "DeathAdder Elite", 69.99m, await GetImageBytesAsync("DeathAdderElite.jpg"), "Ergonomic gaming mouse with advanced optical sensor."),
                new Mouse(5, 16000, "Corsair", "Ironclaw RGB", 59.99m, await GetImageBytesAsync("IronclawRGB.jpg"), "Wireless gaming mouse with customizable RGB lighting."),
                new Mouse(8, 16000, "SteelSeries", "Rival 600", 79.99m, await GetImageBytesAsync("Rival600.webp"), "Dual sensor gaming mouse for precise movement."),
                new Mouse(11, 18000, "ASUS", "ROG Gladius II", 89.99m, await GetImageBytesAsync("ROGGladiusII.jpg"), "Ergonomic gaming mouse with Aura Sync RGB lighting.")
                
            };

            foreach (var mouse in mouseList)
            {
                await mouseManager.CreateAsync(mouse);
                Console.WriteLine($"Mouse {mouse.Model} added successfully.");
            }

            List<PowerSupply> powerSupplyList = new List<PowerSupply>
            {
                new PowerSupply(750, PSUEfficiencyRating.Bronze, PSUFormFactor.ATX, "Corsair", "RM750x", 129.99m, await GetImageBytesAsync("RM750x.jpg"), "Fully modular power supply with Zero RPM fan mode."),
                new PowerSupply(650,PSUEfficiencyRating.Bronze, PSUFormFactor.ATX, "EVGA", "BQ 650W", 79.99m, await GetImageBytesAsync("BQ650W.jpg"), "Semi-modular power supply with 5-year warranty."),
                new PowerSupply(850, PSUEfficiencyRating.Platinum,    PSUFormFactor.ATX, "Seasonic", "Prime PX-850", 199.99m, await GetImageBytesAsync("PrimePX850.jpg"), "Fully modular power supply with hybrid fan control."),
                new PowerSupply(550, PSUEfficiencyRating.Titanium, PSUFormFactor.MicroATX, "SilverStone", "SFX-L 550W", 119.99m, await GetImageBytesAsync("SFXL550W.jpg"), "Small form factor power supply with quiet operation."),
                new PowerSupply(1000, PSUEfficiencyRating.Titanium,PSUFormFactor.SFX, "Thermaltake", "Toughpower GF1 1000W", 229.99m, await GetImageBytesAsync("ToughpowerGF11000W.jpg"), "Fully modular power supply with ultra-quiet operation.")
                
            };

            foreach (var powerSupply in powerSupplyList)
            {
                await powerSupplyManager.CreateAsync(powerSupply);
                Console.WriteLine($"Power Supply {powerSupply.Model} added successfully.");
            }

            List<RAM> ramList = new List<RAM>
            {
                new RAM(16, 3200, RAMType.DDR4, "Corsair", "Vengeance LPX", 79.99m, await GetImageBytesAsync("VengeanceLPX.jpg"), "High-performance DDR4 memory kit."),
                new RAM(32, 3600, RAMType.DDR4, "G.Skill", "Trident Z RGB", 159.99m, await GetImageBytesAsync("TridentZRGB.webp"), "RGB DDR4 memory with customizable lighting."),
                new RAM(8, 3000, RAMType.DDR4, "Crucial", "Ballistix Sport LT", 39.99m, await GetImageBytesAsync("BallistixSportLT.jpg"), "Budget-friendly DDR4 memory for mainstream users."),
                new RAM(64, 3200, RAMType.DDR4, "HyperX", "Predator RGB", 299.99m, await GetImageBytesAsync("PredatorRGB.jpg"), "High-capacity DDR4 memory with RGB lighting."),
                new RAM(16, 3200, RAMType.DDR4, "ADATA", "XPG Spectrix D41", 89.99m, await GetImageBytesAsync("XPGSpectrixD41.jpg"), "DDR4 memory with integrated RGB lighting.")
            };
                

            foreach (var ram in ramList)
            {
                await ramManager.CreateAsync(ram);
                Console.WriteLine($"RAM {ram.Model} added successfully.");
            }

            List<Storage> storageList = new List<Storage>
            {
                new Storage(1000, StorageType.SSD, InterfaceType.SATA, 550, 520, "Samsung", "860 EVO", 99.99m, await GetImageBytesAsync("860EVO.jpg"), "SATA SSD with high reliability and performance."),
                new Storage(500, StorageType.NVMe, InterfaceType.PCIe, 3500, 2500, "Western Digital", "WD Black SN750", 79.99m, await GetImageBytesAsync("SN750.webp"), "NVMe SSD with gaming performance."),
                new Storage(2000, StorageType.SSD, InterfaceType.SATA, 560, 530, "Crucial", "MX500", 219.99m, await GetImageBytesAsync("MX500.jpg"), "SATA SSD with integrated power loss immunity."),
                new Storage(500, StorageType.NVMe, InterfaceType.PCIe, 5000, 4400, "Sabrent", "Rocket Q", 99.99m, await GetImageBytesAsync("RocketQ.webp"), "NVMe SSD with PCIe Gen3 x4 interface."),
                new Storage(4000, StorageType.HDD, InterfaceType.SATA, 210, 140, "Seagate", "BarraCuda", 89.99m, await GetImageBytesAsync("BarraCuda.webp"), "High-capacity HDD for storage-intensive applications.")
                
            };

            foreach (var storage in storageList)
            {
                await storageManager.CreateAsync(storage);
                Console.WriteLine($"Storage {storage.Model} added successfully.");
            }


        }
        private static async Task<byte[]> GetImageBytesAsync(string imageName)
        {


            
            string imagePath = $"D:/Projects/Github Repositories/HardwareStore/product images/{imageName}";


            if (File.Exists(imagePath))
            {
                return await File.ReadAllBytesAsync(imagePath);
            }
            else
            {
                Console.WriteLine($"Image not found: {imagePath}");
                return Array.Empty<byte>(); 
            }
        }
    }
}
