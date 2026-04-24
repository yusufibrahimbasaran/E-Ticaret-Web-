using System;
using System.Linq;
using eticaretsitesi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace eticaretsitesi.Data
{
    public static class DbSeeder
    {
        public static void Seed(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            // Veritabanının oluşturulduğundan emin olalım
            context.Database.EnsureCreated();

            // Mevcut ürünlerin görsellerini güncelle (Repair) - Her zaman çalışmasını istiyoruz
            RepairProductImages(context);

            if (context.Products.Count() > 10)
            {
                return; // Zaten yeterli ürün var, seed'lemeye gerek yok.
            }

            // Önceki verileri temizle (opsiyonel ancak tam temiz bir seed isteniyorsa yapılabilir)
            if (!context.Products.Any() && !context.Categories.Any()) {
                // Herhangi bir şey yoksa normal devam
            }

            var categoryNames = new[] 
            {
                "Kadın", "Erkek", "Anne & Çocuk", "Ev & Yaşam", 
                "Süpermarket", "Kozmetik", "Ayakkabı & Çanta", "Elektronik", "Saat & Aksesuar"
            };

            var brand = new Brand { Name = "Nexa Original", Description = "Nexa kendi markası" };
            context.Brands.Add(brand);
            context.SaveChanges();

            int brandId = brand.Id;
            var random = new Random();

            foreach (var catName in categoryNames)
            {
                var category = new Category { Name = catName, Description = $"{catName} kategorisindeki en iyi ürünler." };
                context.Categories.Add(category);
                context.SaveChanges();

                for (int i = 1; i <= 10; i++)
                {
                    // Bazı ürünleri indirimli gibi göstermek için fiyat belirleme
                    bool isDiscounted = i == 1; // Her kategorinin ilk ürünü indirimli gibi (öne çıkan) olsun
                    decimal originalPrice = random.Next(100, 5000);
                    decimal price = isDiscounted ? originalPrice * 0.7m : originalPrice; // %30 indirim

                    string imageUrl = catName switch
                    {
                        "Kadın" => "/images/categories/kadin.png",
                        "Erkek" => "/images/categories/erkek.png",
                        "Anne & Çocuk" => "/images/categories/anne_cocuk.png",
                        "Ev & Yaşam" => "/images/categories/ev_yasam.png",
                        "Süpermarket" => "/images/categories/supermarket.png",
                        "Kozmetik" => "/images/categories/kozmetik.png",
                        "Ayakkabı & Çanta" => "/images/categories/ayakkabi_canta.png",
                        "Elektronik" => "/images/categories/elektronik.png",
                        "Saat & Aksesuar" => "/images/categories/saat_aksesuar.png",
                        _ => "/images/placeholder.png"
                    };

                    var product = new Product
                    {
                        Name = $"{catName} Ürünü {i}" + (isDiscounted ? " (Büyük İndirim!)" : ""),
                        Description = $"{catName} kategorisine ait yüksek kaliteli ve şık ürün.{(isDiscounted ? " Bu ürüne özel net indirim!" : "")} Detaylı özellikleri ile beklentilerinizi karşılayacak şekilde tasarlandı.",
                        Price = price,
                        Stock = isDiscounted ? random.Next(1, 4) : random.Next(10, 100), // İndirimlilerin stoğu az olsun ki badge çıksın
                        CategoryId = category.Id,
                        BrandId = brandId,
                        ImageUrl = imageUrl
                    };

                    context.Products.Add(product);
                }
                context.SaveChanges();
            }

        }

        private static void RepairProductImages(AppDbContext context)
        {
            var products = context.Products.Include(p => p.Category).ToList();
            foreach (var product in products)
            {
                string categoryName = product.Category?.Name ?? "";
                string imageUrl = categoryName switch
                {
                    "Kadın" => "/images/categories/kadin.png",
                    "Erkek" => "/images/categories/erkek.png",
                    "Anne & Çocuk" => "/images/categories/anne_cocuk.png",
                    "Ev & Yaşam" => "/images/categories/ev_yasam.png",
                    "Süpermarket" => "/images/categories/supermarket.png",
                    "Kozmetik" => "/images/categories/kozmetik.png",
                    "Ayakkabı & Çanta" => "/images/categories/ayakkabi_canta.png",
                    "Elektronik" => "/images/categories/elektronik.png",
                    "Saat & Aksesuar" => "/images/categories/saat_aksesuar.png",
                    _ => "/images/categories/elektronik.png" // Default fallback
                };

                product.ImageUrl = imageUrl;
            }
            context.SaveChanges();
        }
    }
}
