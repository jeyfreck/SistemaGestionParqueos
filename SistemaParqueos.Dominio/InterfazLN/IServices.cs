using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.Dominio.InterfazLN
{
    public interface IClienteService
    {
        Task<Respuesta<List<ClienteDto>>> ObtenerTodosAsync();
        Task<Respuesta<ClienteDto>> ObtenerPorIdAsync(int id);
        Task<Respuesta<ClienteDto>> CrearAsync(ClienteDto dto);
        Task<Respuesta<bool>> ActualizarAsync(int id, ClienteDto dto);
        Task<Respuesta<bool>> EliminarAsync(int id);
    }

    public interface ITipoVehiculoService
    {
        Task<Respuesta<List<TipoVehiculoDto>>> ObtenerTodosAsync();
        Task<Respuesta<TipoVehiculoDto>> ObtenerPorIdAsync(int id);
        Task<Respuesta<TipoVehiculoDto>> CrearAsync(TipoVehiculoDto dto);
        Task<Respuesta<bool>> ActualizarAsync(int id, TipoVehiculoDto dto);
        Task<Respuesta<bool>> EliminarAsync(int id);
    }

    public interface IParqueoService
    {
        Task<Respuesta<List<ParqueoDto>>> ObtenerTodosAsync();
        Task<Respuesta<ParqueoDto>> ObtenerPorIdAsync(int id);
        Task<Respuesta<ParqueoDto>> CrearAsync(ParqueoDto dto);
        Task<Respuesta<bool>> ActualizarAsync(int id, ParqueoDto dto);
        Task<Respuesta<bool>> EliminarAsync(int id);
    }

    public interface IEspacioParqueoService
    {
        Task<Respuesta<List<EspacioParqueoDto>>> ObtenerTodosAsync();
        Task<Respuesta<List<EspacioParqueoDto>>> ObtenerPorParqueoIdAsync(int parqueoId);
        Task<Respuesta<EspacioParqueoDto>> ObtenerPorIdAsync(int id);
        Task<Respuesta<EspacioParqueoDto>> CrearAsync(EspacioParqueoDto dto);
        Task<Respuesta<bool>> ActualizarAsync(int id, EspacioParqueoDto dto);
        Task<Respuesta<bool>> EliminarAsync(int id);
    }

    public interface ITarifaService
    {
        Task<Respuesta<List<TarifaDto>>> ObtenerTodosAsync();
        Task<Respuesta<TarifaDto>> ObtenerPorIdAsync(int id);
        Task<Respuesta<TarifaDto>> CrearAsync(TarifaDto dto);
        Task<Respuesta<bool>> ActualizarAsync(int id, TarifaDto dto);
        Task<Respuesta<bool>> EliminarAsync(int id);
    }

    public interface IVehiculoService
    {
        Task<Respuesta<List<VehiculoDto>>> ObtenerTodosAsync();
        Task<Respuesta<VehiculoDto>> ObtenerPorIdAsync(int id);
        Task<Respuesta<VehiculoDto>> CrearAsync(VehiculoDto dto);
        Task<Respuesta<bool>> ActualizarAsync(int id, VehiculoDto dto);
        Task<Respuesta<bool>> EliminarAsync(int id);
    }

    public interface IIngresoVehiculoService
    {
        Task<Respuesta<List<IngresoVehiculoDto>>> ObtenerTodosAsync();
        Task<Respuesta<List<IngresoVehiculoDto>>> ObtenerActivosAsync();
        Task<Respuesta<IngresoVehiculoDto>> ObtenerPorIdAsync(int id);
        Task<Respuesta<IngresoVehiculoDto>> RegistrarIngresoAsync(RegistrarIngresoDto dto);
        Task<Respuesta<FacturaDto>> RegistrarSalidaAsync(RegistrarSalidaDto dto);
    }

    public interface IFacturaService
    {
        Task<Respuesta<List<FacturaDto>>> ObtenerTodosAsync();
        Task<Respuesta<FacturaDto>> ObtenerPorIdAsync(int id);
    }

    public interface IDashboardService
    {
        Task<Respuesta<DashboardDto>> ObtenerResumenAsync();
    }

    public interface IAuthService
    {
        Task<Respuesta<AuthResponseDto>> LoginAsync(LoginDto dto);
    }
}
