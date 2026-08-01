using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaParqueos.Dominio.Entidades
{
    [Table("Factura")]
    public class Factura
    {
        [Key]
        public int FacturaId { get; set; }

        public int IngresoId { get; set; }

        public DateTime FechaFactura { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "decimal(10, 2)")]
        public decimal HorasCobradas { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal MontoTotal { get; set; }

        public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
        [StringLength(50)]
        public string? CreadoPor { get; set; }
        public DateTime? ActualizadoEn { get; set; }
        [StringLength(50)]
        public string? ActualizadoPor { get; set; }

        [Timestamp]
        public byte[]? RowVer { get; set; }

        [ForeignKey(nameof(IngresoId))]
        public virtual IngresoVehiculo? Ingreso { get; set; }
    }
}
