using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BulkyBooks.Models
{
    [Table("ShoppingCart")]
    public class shoppingCart
    {
        public int Id { get; set; }
        [Required]
        public string UserId { get; set; }
        public string Title { get; set; }
       
        public bool IsDeleted { get; set; } = false;
    }
}
