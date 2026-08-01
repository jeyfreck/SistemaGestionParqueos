using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaParqueos.Dominio.Entidades
{
    [Table("Vehiculo")]
    public class Vehiculo
    {
        [Key]
        public int VehiculoId { get; set; }

        public int ClienteId { get; set; }
        public int TipoVehiculoId { get; set; }

        [Required, StringLength(20)]
        public string Placa { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Marca { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Modelo { get; set; }

        [StringLength(50)]
        public string? Color { get; set; }

        public bool Activo { get; set; } = true;
        public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
        [StringLength(50)]
        public string? CreadoPor { get; set; }
        public DateTime? ActualizadoEn { get; set; }
        [StringLength(50)]
        public string? ActualizadoPor { get; set; }

        [Timestamp]
        public byte[]? RowVer { get; set; }

        [ForeignKey(nameof(ClienteId))]
        public virtual Cliente? Cliente { get; set; }

        [ForeignKey(nameof(TipoVehiculoId))]
        public virtual TipoVehiculo? TipoVehiculo { get; set; }

        public virtual ICollection<IngresoVehiculo> Ingresos { get; set; } = new List<IngresoVehiculo>();
    }
}
