using EF_Core.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core
{
    internal class Program
    {    
        static void CreateDatabase()
        {
            using (var dbcontext = new ShopContext())
            {
                string dbname = dbcontext.Database.GetDbConnection().Database;
                Console.WriteLine(dbname);

                var kq = dbcontext.Database.EnsureCreated();    
                if (kq)
                {
                    Console.WriteLine($"Database {dbname} created successfully.");
                }
                else
                {
                    Console.WriteLine($"Database {dbname} already exists.");
                }
            }
        }
        static void DropDatabase()
        {
            using (var dbcontext = new ShopContext())
            {
                string dbname = dbcontext.Database.GetDbConnection().Database;
                Console.WriteLine(dbname);

                var kq = dbcontext.Database.EnsureDeleted();    
                if (kq)
                {
                    Console.WriteLine($"Database {dbname} Da bi xoa.");
                }
                else
                {
                    Console.WriteLine($"Database {dbname} khong xoa duoc.");
                }
            }
        }
       static void InsertData()
        {
            using (var dbcontext = new ShopContext())
            {
                var c1 = new Category()
                {
                    Name = "Dien thoai",
                    Description = "Dien thoai di dong"
                };
                var c2 = new Category()
                {
                    Name = "Do uong",
                    Description = "Ca loai do uong"
                };
                dbcontext.categories.Add(c1);
                dbcontext.categories.Add(c2);
                dbcontext.SaveChanges();

                var product1 = new Product
                {
                    Name = "Iphone 14 Pro Max",
                    Price = 30000000,
                    CategId = 1
                };
                var product2 = new Product
                {
                    Name = "Samsung",
                    Price = 10000,
                    CategId = 1
                };
                var product3 = new Product
                {
                    Name = "Ruou vang ABC",
                    Price = 5000,
                    CategId =2
                };
                var product4 = new Product
                {
                    Name = "Nokia Xyz",
                    Price = 600000,
                    CategId = 1
                };
                var product5 = new Product
                {
                    Name = "Cafe Xyz",
                    Price = 700000,
                    CategId = 2
                };
                var product6 = new Product
                {
                    Name = "Nuoc ngot",
                    Price = 5000,
                    CategId = 2
                };
                var product7 = new Product
                {
                    Name = "Bia",
                    Price =600,
                    CategId = 2
                };
                dbcontext.products.Add(product1);
                dbcontext.products.Add(product2);
                dbcontext.products.Add(product3);
                dbcontext.products.Add(product4);
                dbcontext.products.Add(product5);
                dbcontext.SaveChanges();
            }
        }
        static void Main(string[] args)
        {
            DropDatabase();
            CreateDatabase();
            //InsertData();

            /*using (var dbcontext = new ShopContext())
            {
                var kq = from p in dbcontext.products
                          join c in dbcontext.categories on p.CategId equals c.CategoryId
                          select new { 
                              ten =p.Name, 
                              gia = p.Price, 
                              danhmuc = c.Name};

                kq.ToList().ForEach(p => Console.WriteLine(p));

            }*/
        }
    }
}
