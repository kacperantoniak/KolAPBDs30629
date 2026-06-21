using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kol.Entities
{
    [Table("Mechanic")]
    public class Mechanic
    {
        [Key]
        [Column("mechanic_id")]
        public int Id { get; set; }

        [Column("first_name")]
        [MaxLength(100)]
        public string FirstName { get; set; } = null!;

        [Column("last_name")]
        [MaxLength(100)]
        public string LastName { get; set; } = null!;

        [Column("licence_number")]
        [MaxLength(14)]
        public string LicenceNumber { get; set; } = null!;

        public ICollection<Visit> Visits { get; set; } = null!;
    }
}
