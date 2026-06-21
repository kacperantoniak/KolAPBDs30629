using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kol.Entities
{
    [Table("Visit")]
    public class Visit
    {
        [Key]
        [Column("visit_id")]
        public int VisitId { get; set; }

        [ForeignKey(nameof(Client))]
        [Column("client_id")]
        public int ClientId { get; set; }

        [ForeignKey(nameof(Mechanic))]
        [Column("mechanic_id")]
        public int MechanicId { get; set; }

        [Column("date")]
        public DateTime Date { get; set; }

        public Mechanic Mechanic { get; set; } = null!;
        public Client Client { get; set; } = null!;
        public ICollection<VisitService> Visits { get; set; } = null!;
    }
}
