using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kol.Entities
{
    [Table("Visit_Service")]
    [PrimaryKey(nameof(VisitId), nameof(ServiceId))]
    public class VisitService
    {
        [Column("visit_id")]
        [ForeignKey(nameof(Visit))]
        public int VisitId { get; set; }

        [Column("service_id")]
        [ForeignKey(nameof(Service))]
        public int ServiceId { get; set; }

        [Column("service_fee", TypeName ="decimal(10,2)")]
        public decimal ServiceFee { get; set; }

        public Service Service { get; set; } = null!;
        public Visit Visit { get; set; } = null!;
    }
}
