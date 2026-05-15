using Microsoft.EntityFrameworkCore;
using ProductManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProductManagement.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext context)
        {
            context.Database.EnsureDeleted();
            context.Database.Migrate();

            if (!context.Users.Any())
            {
                context.Users.AddRange(
                    new User { Username = "admin", Password = "123", Role = "ADMIN" },
                    new User { Username = "user", Password = "123", Role = "USER" }
                );
            }

            if (!context.Products.Any())
            {
                var suppliers = new[] { "Gıda Toptan A.Ş.", "Bereket Dağıtım", "Hızlı Tedarik", "Marmara Toptan", "Güven Ticaret" };

                var realisticProducts = new[]
                {
                    new { Brand = "Ülker", Name = "Çikolatalı Gofret 35g", Category = "Atıştırmalıklar" },
                    new { Brand = "Ülker", Name = "Piko Bisküvi", Category = "Atıştırmalıklar" },
                    new { Brand = "Ülker", Name = "Çizi Kraker", Category = "Atıştırmalıklar" },
                    new { Brand = "Eti", Name = "Burçak Bisküvi", Category = "Atıştırmalıklar" },
                    new { Brand = "Eti", Name = "Popkek", Category = "Atıştırmalıklar" },
                    new { Brand = "Eti", Name = "Canga", Category = "Atıştırmalıklar" },
                    new { Brand = "Sütaş", Name = "Tam Yağlı Süt 1L", Category = "Temel Gıda" },
                    new { Brand = "Sütaş", Name = "Süzme Peynir 500g", Category = "Temel Gıda" },
                    new { Brand = "Sütaş", Name = "Ayran 2L", Category = "İçecekler" },
                    new { Brand = "Pınar", Name = "Labne Peynir 400g", Category = "Temel Gıda" },
                    new { Brand = "Pınar", Name = "Yarım Yağlı Süt 1L", Category = "Temel Gıda" },
                    new { Brand = "Coca-Cola", Name = "Kola 2.5L", Category = "İçecekler" },
                    new { Brand = "Coca-Cola", Name = "Kola Şekersiz 1L", Category = "İçecekler" },
                    new { Brand = "Fanta", Name = "Limon Aromalı İçecek 1L", Category = "İçecekler" },
                    new { Brand = "Lipton", Name = "Yellow Label Çay 1000g", Category = "İçecekler" },
                    new { Brand = "Lipton", Name = "Ice Tea Şeftali 1L", Category = "İçecekler" },
                    new { Brand = "Torku", Name = "Toz Şeker 1kg", Category = "Temel Gıda" },
                    new { Brand = "Torku", Name = "Küp Şeker 750g", Category = "Temel Gıda" },
                    new { Brand = "Torku", Name = "Banada Kakaolu Krem", Category = "Atıştırmalıklar" },
                    new { Brand = "Doğuş", Name = "Karadeniz Tiryaki Çayı 1kg", Category = "İçecekler" },
                    new { Brand = "Nestle", Name = "Damak Kare Çikolata", Category = "Atıştırmalıklar" },
                    new { Brand = "Nestle", Name = "Nescafe Gold 100g", Category = "İçecekler" },
                    new { Brand = "Domestos", Name = "Çamaşır Suyu 750ml", Category = "Temizlik Ürünleri" },
                    new { Brand = "Fairy", Name = "Bulaşık Deterjanı 1L", Category = "Temizlik Ürünleri" },
                    new { Brand = "Pril", Name = "Bulaşık Tableti 30''lu", Category = "Temizlik Ürünleri" },
                    new { Brand = "Omo", Name = "Yüzey Temizleyici 1.5L", Category = "Temizlik Ürünleri" }, // escaped
                    new { Brand = "Pantene", Name = "Onarıcı Şampuan 500ml", Category = "Kişisel Bakım" },
                    new { Brand = "Clear", Name = "Diş Macunu 50ml", Category = "Kişisel Bakım" },
                    new { Brand = "Nivea", Name = "Deodorant Sprey 150ml", Category = "Kişisel Bakım" },
                    new { Brand = "Duracell", Name = "AA Kalem Pil 4''lü", Category = "Diğer" }
                };

                var random = new Random();
                var products = new List<Product>();

                for (int i = 1; i <= 50; i++)
                {
                    var item = realisticProducts[random.Next(realisticProducts.Length)];

                    products.Add(new Product
                    {
                        Name = item.Name,
                        Brand = item.Brand,
                        Category = item.Category,
                        Supplier = suppliers[random.Next(suppliers.Length)],
                        Quantity = random.Next(5, 200),
                        CriticalStockLevel = random.Next(10, 30),
                        ShelfNumber = $"RAF-{random.Next(1, 10)}-{char.ConvertFromUtf32(65 + random.Next(0, 5))}",
                        PurchasePrice = (decimal)(random.NextDouble() * 50 + 5),
                        SalePrice = (decimal)(random.NextDouble() * 70 + 20),
                        ExpirationDate = DateTime.Now.AddDays(random.Next(-5, 365)),
                        ImageData = null
                    });
                }
                context.Products.AddRange(products);
            }

            context.SaveChanges();
        }
    }
}
