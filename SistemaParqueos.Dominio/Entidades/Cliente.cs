using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaParqueos.Dominio.Entidades
{
    [Table("Cliente")]
    public class Cliente
    {
        [Key]
        public int ClienteId { get; set; }

        [Required, StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string Apellidos { get; set; } = string.Empty;

        [Required, StringLength(25)]
        public string Cedula { get; set; } = string.Empty;

        [StringLength(25)]
        public string? Telefono { get; set; }

        [StringLength(254)]
        public string? Correo { get; set; }

        public bool Activo { get; set; } = true;
        public DateTime CreadoEn { get; set; } = DateTime.UtcNow;
        [StringLength(50)]
        public string? CreadoPor { get; set; }
        public DateTime? ActualizadoEn { get; set; }
        [StringLength(50)]
        public string? ActualizadoPor { get; set; }

        [Timestamp]
        public byte[]? RowVer { get; set; }

        public virtual ICollection<Vehiculo> Vehiculos { get; set; } = new List<Vehiculo>();
    }
}
