using SistemaParqueos.Dominio.Entidades;

namespace SistemaParqueos.Dominio.InterfacesAD
{
    public interface IClienteRepository
    {
        Task<List<Cliente>> ObtenerTodosAsync();
        Task<Cliente?> ObtenerPorIdAsync(int id);
        Task<Cliente?> ObtenerPorCedulaAsync(string cedula);
        Task<Cliente> CrearAsync(Cliente cliente);
        Task<bool> ActualizarAsync(Cliente cliente);
        Task<bool> EliminarAsync(int id);
        Task<bool> ExisteCedulaAsync(string cedula, int? clienteIdExcluir = null);
    }

    public interface ITipoVehiculoRepository
    {
        Task<List<TipoVehiculo>> ObtenerTodosAsync();
        Task<TipoVehiculo?> ObtenerPorIdAsync(int id);
        Task<TipoVehiculo> CrearAsync(TipoVehiculo tipoVehiculo);
        Task<bool> ActualizarAsync(TipoVehiculo tipoVehiculo);
        Task<bool> EliminarAsync(int id);
    }

    public interface IParqueoRepository
    {
        Task<List<Parqueo>> ObtenerTodosAsync();
        Task<Parqueo?> ObtenerPorIdAsync(int id);
        Task<Parqueo> CrearAsync(Parqueo parqueo);
        Task<bool> ActualizarAsync(Parqueo parqueo);
        Task<bool> EliminarAsync(int id);
    }

    public interface IEspacioParqueoRepository
    {
        Task<List<EspacioParqueo>> ObtenerTodosAsync();
        Task<List<EspacioParqueo>> ObtenerPorParqueoIdAsync(int parqueoId);
        Task<EspacioParqueo?> ObtenerPorIdAsync(int id);
        Task<EspacioParqueo> CrearAsync(EspacioParqueo espacio);
        Task<bool> ActualizarAsync(EspacioParqueo espacio);
        Task<bool> EliminarAsync(int id);
        Task<bool> ExisteNumeroEspacioAsync(int parqueoId, string numeroEspacio, int? espacioIdExcluir = null);
        Task<int> ContarDisponiblesAsync(int? parqueoId = null);
        Task<int> ContarTotalAsync(int? parqueoId = null);
    }

    public interface ITarifaRepository
    {
        Task<List<Tarifa>> ObtenerTodosAsync();
        Task<Tarifa?> ObtenerPorIdAsync(int id);
        Task<Tarifa?> ObtenerPorTipoVehiculoAsync(int tipoVehiculoId);
        Task<Tarifa> CrearAsync(Tarifa tarifa);
        Task<bool> ActualizarAsync(Tarifa tarifa);
        Task<bool> EliminarAsync(int id);
    }

    public interface IVehiculoRepository
    {
        Task<List<Vehiculo>> ObtenerTodosAsync();
        Task<Vehiculo?> ObtenerPorIdAsync(int id);
        Task<Vehiculo?> ObtenerPorPlacaAsync(string placa);
        Task<Vehiculo> CrearAsync(Vehiculo vehiculo);
        Task<bool> ActualizarAsync(Vehiculo vehiculo);
        Task<bool> EliminarAsync(int id);
        Task<bool> ExistePlacaAsync(string placa, int? vehiculoIdExcluir = null);
    }

    public interface IIngresoVehiculoRepository
    {
        Task<List<IngresoVehiculo>> ObtenerTodosAsync();
        Task<List<IngresoVehiculo>> ObtenerActivosAsync();
        Task<IngresoVehiculo?> ObtenerPorIdAsync(int id);
        Task<IngresoVehiculo?> ObtenerActivoPorVehiculoIdAsync(int vehiculoId);
        Task<IngresoVehiculo> CrearAsync(IngresoVehiculo ingreso);
        Task<bool> ActualizarAsync(IngresoVehiculo ingreso);
        Task<int> ContarIngresadosHoyAsync();
    }

    public interface IFacturaRepository
    {
        Task<List<Factura>> ObtenerTodosAsync();
        Task<Factura?> ObtenerPorIdAsync(int id);
        Task<Factura?> ObtenerPorIngresoIdAsync(int ingresoId);
        Task<Factura> CrearAsync(Factura factura);
        Task<decimal> ObtenerFacturacionDiariaAsync(DateTime fecha);
        Task<decimal> ObtenerFacturacionMensualAsync(int ano, int mes);
    }
}
