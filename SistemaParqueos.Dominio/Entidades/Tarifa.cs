using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaParqueos.Dominio.Entidades
{
    [Table("Tarifa")]
    public class Tarifa
    {
        [Key]
        public int TarifaId { get; set; }

        public int TipoVehiculoId { get; set; }

        [Required, StringLength(100)]
        public string Descripcion { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18, 2)")]
        public decimal MontoHora { get; set; }

        public bool Activo { get; set; } = true;
        public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
        [StringLength(50)]
        public string? CreadoPor { get; set; }
        public DateTime? ActualizadoEn { get; set; }
        [StringLength(50)]
        public string? ActualizadoPor { get; set; }

        [Timestamp]
        public byte[]? RowVer { get; set; }

        [ForeignKey(nameof(TipoVehiculoId))]
        public virtual TipoVehiculo? TipoVehiculo { get; set; }
    }
}
