using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kol.Entities
{
    [Table("Service")]
    public class Service
    {
        [Key]
        [Column("service_id")]
        public int ServiceId { get; set; }

        [Column("name")]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        [Column("base_fee", TypeName = "decimal(10,2)")]
        public double Base_Fee { get; set; }

        public ICollection<VisitService> Visits { get; set; } = null!;
    }
}
