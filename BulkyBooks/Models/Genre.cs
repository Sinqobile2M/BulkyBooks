using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BulkyBooks.Models
{
    [Table("Genres")]

    public class Genre
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string GenreName { get; set; }
        public List<Book> Books { get; set; }

    }
}
