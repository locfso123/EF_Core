using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core.Models
{
    //[Table("Product")]
    public class Product
    {
        //[Key]
        public int ProductId { get; set; }

        //[Required]
        //[StringLength(50)]
        //[Column("Tensanpham", TypeName = "ntext")]
        public string Name { get; set; }

        [Column(TypeName = "money")]
        public decimal Price { get; set; }

        public int? CategId { get; set; }
        //[ForeignKey("CategId")]
        //[Required]
        public virtual Category Category { get; set; }


        public int? CategId2 { get; set; }
        //[ForeignKey("CategId2")]
        ////[Required]
        //[InverseProperty("Products")]
        public virtual Category Category2 { get; set; }

        public void PrintInfo()
        {
            Console.WriteLine($"ProductId: {ProductId}, Name: {Name}, Price: {Price}");
        }
    }
}
