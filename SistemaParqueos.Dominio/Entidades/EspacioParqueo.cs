using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaParqueos.Dominio.Entidades
{
    [Table("EspacioParqueo")]
    public class EspacioParqueo
    {
        [Key]
        public int EspacioId { get; set; }

        public int ParqueoId { get; set; }

        [Required, StringLength(20)]
        public string NumeroEspacio { get; set; } = string.Empty;

        public bool Disponible { get; set; } = true;
        public bool Activo { get; set; } = true;
        public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
        [StringLength(50)]
        public string? CreadoPor { get; set; }
        public DateTime? ActualizadoEn { get; set; }
        [StringLength(50)]
        public string? ActualizadoPor { get; set; }

        [Timestamp]
        public byte[]? RowVer { get; set; }

        [ForeignKey(nameof(ParqueoId))]
        public virtual Parqueo? Parqueo { get; set; }

        public virtual ICollection<IngresoVehiculo> Ingresos { get; set; } = new List<IngresoVehiculo>();
    }
}
