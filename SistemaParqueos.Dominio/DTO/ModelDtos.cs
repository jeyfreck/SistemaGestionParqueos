using System.ComponentModel.DataAnnotations;

namespace SistemaParqueos.Dominio.DTO
{
    public class ClienteDto
    {
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Los apellidos son obligatorios")]
        [StringLength(150, ErrorMessage = "Los apellidos no pueden exceder 150 caracteres")]
        public string Apellidos { get; set; } = string.Empty;

        [Required(ErrorMessage = "La cédula es obligatoria")]
        [StringLength(25, ErrorMessage = "La cédula no puede exceder 25 caracteres")]
        public string Cedula { get; set; } = string.Empty;

        [StringLength(25)]
        public string? Telefono { get; set; }

        [EmailAddress(ErrorMessage = "El correo electrónico no tiene un formato válido")]
        [StringLength(254)]
        public string? Correo { get; set; }

        public bool Activo { get; set; } = true;
    }

    public class TipoVehiculoDto
    {
        public int TipoVehiculoId { get; set; }

        [Required(ErrorMessage = "La descripción del tipo de vehículo es obligatoria")]
        [StringLength(100)]
        public string Descripcion { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;
    }

    public class ParqueoDto
    {
        public int ParqueoId { get; set; }

        [Required(ErrorMessage = "El nombre del parqueo es obligatorio")]
        [StringLength(150)]
        public string NombreParqueo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La dirección es obligatoria")]
        [StringLength(250)]
        public string Direccion { get; set; } = string.Empty;

        [StringLength(25)]
        public string? Telefono { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La capacidad total debe ser mayor a cero")]
        public int CapacidadTotal { get; set; }

        public int EspaciosDisponiblesCount { get; set; }

        public bool Activo { get; set; } = true;
    }

    public class EspacioParqueoDto
    {
        public int EspacioId { get; set; }

        [Required(ErrorMessage = "El parqueo es obligatorio")]
        public int ParqueoId { get; set; }

        public string? NombreParqueo { get; set; }

        [Required(ErrorMessage = "El número de espacio es obligatorio")]
        [StringLength(20)]
        public string NumeroEspacio { get; set; } = string.Empty;

        public bool Disponible { get; set; } = true;
        public bool Activo { get; set; } = true;
    }

    public class TarifaDto
    {
        public int TarifaId { get; set; }

        [Required(ErrorMessage = "El tipo de vehículo es obligatorio")]
        public int TipoVehiculoId { get; set; }

        public string? DescripcionTipoVehiculo { get; set; }

        [Required(ErrorMessage = "La descripción de la tarifa es obligatoria")]
        [StringLength(100)]
        public string Descripcion { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue, ErrorMessage = "El monto por hora debe ser mayor a cero")]
        public decimal MontoHora { get; set; }

        public bool Activo { get; set; } = true;
    }

    public class VehiculoDto
    {
        public int VehiculoId { get; set; }

        [Required(ErrorMessage = "El cliente es obligatorio")]
        public int ClienteId { get; set; }

        public string? NombreCliente { get; set; }

        [Required(ErrorMessage = "El tipo de vehículo es obligatorio")]
        public int TipoVehiculoId { get; set; }

        public string? DescripcionTipoVehiculo { get; set; }

        [Required(ErrorMessage = "La placa es obligatoria")]
        [StringLength(20)]
        public string Placa { get; set; } = string.Empty;

        [Required(ErrorMessage = "La marca es obligatoria")]
        [StringLength(100)]
        public string Marca { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Modelo { get; set; }

        [StringLength(50)]
        public string? Color { get; set; }

        public bool Activo { get; set; } = true;
    }

    public class IngresoVehiculoDto
    {
        public int IngresoId { get; set; }
        public int VehiculoId { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string MarcaModelo { get; set; } = string.Empty;
        public string NombreCliente { get; set; } = string.Empty;
        public int EspacioId { get; set; }
        public string NumeroEspacio { get; set; } = string.Empty;
        public string NombreParqueo { get; set; } = string.Empty;
        public DateTime FechaIngreso { get; set; }
        public DateTime? FechaSalida { get; set; }
        public string Estado { get; set; } = "ACTIVO";
        public decimal? HorasCalculadas { get; set; }
        public decimal? MontoCalculado { get; set; }
    }

    public class RegistrarIngresoDto
    {
        [Required(ErrorMessage = "El vehículo es obligatorio")]
        public int VehiculoId { get; set; }

        [Required(ErrorMessage = "El espacio de parqueo es obligatorio")]
        public int EspacioId { get; set; }
    }

    public class RegistrarSalidaDto
    {
        [Required(ErrorMessage = "El ID del ingreso es obligatorio")]
        public int IngresoId { get; set; }
    }

    public class FacturaDto
    {
        public int FacturaId { get; set; }
        public int IngresoId { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string NombreCliente { get; set; } = string.Empty;
        public string CedulaCliente { get; set; } = string.Empty;
        public string NumeroEspacio { get; set; } = string.Empty;
        public string TipoVehiculo { get; set; } = string.Empty;
        public DateTime FechaIngreso { get; set; }
        public DateTime FechaSalida { get; set; }
        public DateTime FechaFactura { get; set; }
        public decimal HorasCobradas { get; set; }
        public decimal MontoTotal { get; set; }
    }

    public class DashboardDto
    {
        public int VehiculosIngresadosHoy { get; set; }
        public int EspaciosDisponibles { get; set; }
        public int TotalEspacios { get; set; }
        public decimal FacturacionDiaria { get; set; }
        public decimal FacturacionMensual { get; set; }
        public List<IngresoVehiculoDto> IngresosRecientes { get; set; } = new List<IngresoVehiculoDto>();
    }

    public class LoginDto
    {
        [Required(ErrorMessage = "El usuario es obligatorio")]
        public string Usuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        public string Password { get; set; } = string.Empty;
    }

    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string Usuario { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
    }
}
