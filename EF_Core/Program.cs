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
            using (var dbcontext = new ProductDbContext())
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
            using (var dbcontext = new ProductDbContext())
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
        static void InsertProduct()
        {
            using (var dbcontext = new ProductDbContext())
            {
                var products = new object[] {
                    new Product
                {
                    Name = "Product 3",
                    Provider = "Provider 3"
                },

                       new Product
                {
                    Name = "Product 4",
                    Provider = "Provider 4"
                },
                          new Product
                {
                    Name = "Product 5",
                    Provider = "Provider 5"
                }
            };
                dbcontext.AddRange(products);
                var number_row = dbcontext.SaveChanges();
                Console.WriteLine($"Da chen {number_row} du lieu.");
            }
        }
        static void ReadProduct()
        {
            using (var dbcontext = new ProductDbContext())
            {
                var qr = from p in dbcontext.products
                           where p.ProductId>=3
                         select p;
                qr.ToList().ForEach(p => p.PrintInfo());
            }
        }
        static void RenameProduct(int id, string newName)
        {
            using (var dbcontext = new ProductDbContext())
            {
                var product = dbcontext.products.FirstOrDefault(p => p.ProductId == id);
                if (product != null)
                {
                    product.Name = newName;
                    var number_row = dbcontext.SaveChanges();
                    Console.WriteLine($"Da cap nhat {number_row} du lieu.");
                }
                else
                {
                    Console.WriteLine($"Khong tim thay san pham co ProductId {id}.");
                }
            }
        }

        static void DeleteProduct(int id)
        {
            using (var dbcontext = new ProductDbContext())
            {
                var product = dbcontext.products.FirstOrDefault(p => p.ProductId == id);
                if (product != null)
                {
                    dbcontext.products.Remove(product);
                    var number_row = dbcontext.SaveChanges();
                    Console.WriteLine($"Da xoa {number_row} du lieu.");
                }
                else
                {
                    Console.WriteLine($"Khong tim thay san pham co ProductId {id}.");
                }
            }
        }
        static void Main(string[]   args)
        {
            ReadProduct();
        }
    }
}
