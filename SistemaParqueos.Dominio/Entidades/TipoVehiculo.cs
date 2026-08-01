using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaParqueos.Dominio.Entidades
{
    [Table("TipoVehiculo")]
    public class TipoVehiculo
    {
        [Key]
        public int TipoVehiculoId { get; set; }

        [Required, StringLength(100)]
        public string Descripcion { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;
        public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
        [StringLength(50)]
        public string? CreadoPor { get; set; }
        public DateTime? ActualizadoEn { get; set; }
        [StringLength(50)]
        public string? ActualizadoPor { get; set; }

        [Timestamp]
        public byte[]? RowVer { get; set; }

        public virtual ICollection<Tarifa> Tarifas { get; set; } = new List<Tarifa>();
        public virtual ICollection<Vehiculo> Vehiculos { get; set; } = new List<Vehiculo>();
    }
}
