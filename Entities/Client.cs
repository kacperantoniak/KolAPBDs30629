using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kol.Entities
{
    [Table("Client")]
    public class Client
    {
        [Key]
        [Column("client_id")]
        public int Id { get; set; }

        [Column("first_name")]
        [MaxLength(100)]
        public string FirstName { get; set; } = null!;

        [Column("last_name")]
        [MaxLength(100)]
        public string LastName { get; set; } = null!;

        [Column("date_of_birth")]
        public DateTime BirthDate { get; set; }

        public ICollection<Visit> Visits { get; set; } = null!;
    }
}
