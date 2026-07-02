using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core.Models
{
    [Table("product")]
    internal class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [StringLength(50)]
        public string Provider { get; set; }
        public void PrintInfo()
        {
            Console.WriteLine($"ProductId: {ProductId}, Name: {Name}, Provider: {Provider}");
        }
    }
}
