using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaParqueos.Dominio.Entidades
{
    [Table("Parqueo")]
    public class Parqueo
    {
        [Key]
        public int ParqueoId { get; set; }

        [Required, StringLength(150)]
        public string NombreParqueo { get; set; } = string.Empty;

        [Required, StringLength(250)]
        public string Direccion { get; set; } = string.Empty;

        [StringLength(25)]
        public string? Telefono { get; set; }

        public int CapacidadTotal { get; set; }

        public bool Activo { get; set; } = true;
        public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
        [StringLength(50)]
        public string? CreadoPor { get; set; }
        public DateTime? ActualizadoEn { get; set; }
        [StringLength(50)]
        public string? ActualizadoPor { get; set; }

        [Timestamp]
        public byte[]? RowVer { get; set; }

        public virtual ICollection<EspacioParqueo> Espacios { get; set; } = new List<EspacioParqueo>();
    }
}
