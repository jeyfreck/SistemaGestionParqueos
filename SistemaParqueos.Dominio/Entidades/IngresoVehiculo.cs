using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaParqueos.Dominio.Entidades
{
    [Table("IngresoVehiculo")]
    public class IngresoVehiculo
    {
        [Key]
        public int IngresoId { get; set; }

        public int VehiculoId { get; set; }
        public int EspacioId { get; set; }

        public DateTime FechaIngreso { get; set; } = DateTime.UtcNow;
        public DateTime? FechaSalida { get; set; }

        [Required, StringLength(20)]
        public string Estado { get; set; } = "ACTIVO";

        public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
        [StringLength(50)]
        public string? CreadoPor { get; set; }
        public DateTime? ActualizadoEn { get; set; }
        [StringLength(50)]
        public string? ActualizadoPor { get; set; }

        [Timestamp]
        public byte[]? RowVer { get; set; }

        [ForeignKey(nameof(VehiculoId))]
        public virtual Vehiculo? Vehiculo { get; set; }

        [ForeignKey(nameof(EspacioId))]
        public virtual EspacioParqueo? Espacio { get; set; }

        public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();
    }
}
