using Microsoft.EntityFrameworkCore;
using SistemaParqueos.AccesoDatos.Contexto;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.Dominio.InterfacesAD;

namespace SistemaParqueos.AccesoDatos.Implementaciones
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly ParqueosDbContext _context;

        public ClienteRepository(ParqueosDbContext context)
        {
            _context = context;
        }

        public async Task<List<Cliente>> ObtenerTodosAsync()
        {
            return await _context.Clientes.AsNoTracking().ToListAsync();
        }

        public async Task<Cliente?> ObtenerPorIdAsync(int id)
        {
            return await _context.Clientes.FindAsync(id);
        }

        public async Task<Cliente?> ObtenerPorCedulaAsync(string cedula)
        {
            return await _context.Clientes.FirstOrDefaultAsync(c => c.Cedula == cedula);
        }

        public async Task<Cliente> CrearAsync(Cliente cliente)
        {
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
            return cliente;
        }

        public async Task<bool> ActualizarAsync(Cliente cliente)
        {
            _context.Clientes.Update(cliente);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return false;
            _context.Clientes.Remove(cliente);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExisteCedulaAsync(string cedula, int? clienteIdExcluir = null)
        {
            return await _context.Clientes.AnyAsync(c => c.Cedula == cedula && (!clienteIdExcluir.HasValue || c.ClienteId != clienteIdExcluir.Value));
        }
    }

    public class TipoVehiculoRepository : ITipoVehiculoRepository
    {
        private readonly ParqueosDbContext _context;

        public TipoVehiculoRepository(ParqueosDbContext context)
        {
            _context = context;
        }

        public async Task<List<TipoVehiculo>> ObtenerTodosAsync()
        {
            return await _context.TiposVehiculo.AsNoTracking().ToListAsync();
        }

        public async Task<TipoVehiculo?> ObtenerPorIdAsync(int id)
        {
            return await _context.TiposVehiculo.FindAsync(id);
        }

        public async Task<TipoVehiculo> CrearAsync(TipoVehiculo tipoVehiculo)
        {
            _context.TiposVehiculo.Add(tipoVehiculo);
            await _context.SaveChangesAsync();
            return tipoVehiculo;
        }

        public async Task<bool> ActualizarAsync(TipoVehiculo tipoVehiculo)
        {
            _context.TiposVehiculo.Update(tipoVehiculo);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var tipo = await _context.TiposVehiculo.FindAsync(id);
            if (tipo == null) return false;
            _context.TiposVehiculo.Remove(tipo);
            return await _context.SaveChangesAsync() > 0;
        }
    }

    public class ParqueoRepository : IParqueoRepository
    {
        private readonly ParqueosDbContext _context;

        public ParqueoRepository(ParqueosDbContext context)
        {
            _context = context;
        }

        public async Task<List<Parqueo>> ObtenerTodosAsync()
        {
            return await _context.Parqueos
                .Include(p => p.Espacios)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Parqueo?> ObtenerPorIdAsync(int id)
        {
            return await _context.Parqueos
                .Include(p => p.Espacios)
                .FirstOrDefaultAsync(p => p.ParqueoId == id);
        }

        public async Task<Parqueo> CrearAsync(Parqueo parqueo)
        {
            _context.Parqueos.Add(parqueo);
            await _context.SaveChangesAsync();
            return parqueo;
        }

        public async Task<bool> ActualizarAsync(Parqueo parqueo)
        {
            _context.Parqueos.Update(parqueo);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var parqueo = await _context.Parqueos.FindAsync(id);
            if (parqueo == null) return false;
            _context.Parqueos.Remove(parqueo);
            return await _context.SaveChangesAsync() > 0;
        }
    }

    public class EspacioParqueoRepository : IEspacioParqueoRepository
    {
        private readonly ParqueosDbContext _context;

        public EspacioParqueoRepository(ParqueosDbContext context)
        {
            _context = context;
        }

        public async Task<List<EspacioParqueo>> ObtenerTodosAsync()
        {
            return await _context.EspaciosParqueo
                .Include(e => e.Parqueo)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<EspacioParqueo>> ObtenerPorParqueoIdAsync(int parqueoId)
        {
            return await _context.EspaciosParqueo
                .Include(e => e.Parqueo)
                .Where(e => e.ParqueoId == parqueoId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<EspacioParqueo?> ObtenerPorIdAsync(int id)
        {
            return await _context.EspaciosParqueo
                .Include(e => e.Parqueo)
                .FirstOrDefaultAsync(e => e.EspacioId == id);
        }

        public async Task<EspacioParqueo> CrearAsync(EspacioParqueo espacio)
        {
            _context.EspaciosParqueo.Add(espacio);
            await _context.SaveChangesAsync();
            return espacio;
        }

        public async Task<bool> ActualizarAsync(EspacioParqueo espacio)
        {
            _context.EspaciosParqueo.Update(espacio);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var espacio = await _context.EspaciosParqueo.FindAsync(id);
            if (espacio == null) return false;
            _context.EspaciosParqueo.Remove(espacio);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExisteNumeroEspacioAsync(int parqueoId, string numeroEspacio, int? espacioIdExcluir = null)
        {
            return await _context.EspaciosParqueo.AnyAsync(e =>
                e.ParqueoId == parqueoId &&
                e.NumeroEspacio == numeroEspacio &&
                (!espacioIdExcluir.HasValue || e.EspacioId != espacioIdExcluir.Value));
        }

        public async Task<int> ContarDisponiblesAsync(int? parqueoId = null)
        {
            return await _context.EspaciosParqueo
                .Where(e => e.Disponible && e.Activo && (!parqueoId.HasValue || e.ParqueoId == parqueoId.Value))
                .CountAsync();
        }

        public async Task<int> ContarTotalAsync(int? parqueoId = null)
        {
            return await _context.EspaciosParqueo
                .Where(e => e.Activo && (!parqueoId.HasValue || e.ParqueoId == parqueoId.Value))
                .CountAsync();
        }
    }

    public class TarifaRepository : ITarifaRepository
    {
        private readonly ParqueosDbContext _context;

        public TarifaRepository(ParqueosDbContext context)
        {
            _context = context;
        }

        public async Task<List<Tarifa>> ObtenerTodosAsync()
        {
            return await _context.Tarifas
                .Include(t => t.TipoVehiculo)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Tarifa?> ObtenerPorIdAsync(int id)
        {
            return await _context.Tarifas
                .Include(t => t.TipoVehiculo)
                .FirstOrDefaultAsync(t => t.TarifaId == id);
        }

        public async Task<Tarifa?> ObtenerPorTipoVehiculoAsync(int tipoVehiculoId)
        {
            return await _context.Tarifas
                .Include(t => t.TipoVehiculo)
                .FirstOrDefaultAsync(t => t.TipoVehiculoId == tipoVehiculoId && t.Activo);
        }

        public async Task<Tarifa> CrearAsync(Tarifa tarifa)
        {
            _context.Tarifas.Add(tarifa);
            await _context.SaveChangesAsync();
            return tarifa;
        }

        public async Task<bool> ActualizarAsync(Tarifa tarifa)
        {
            _context.Tarifas.Update(tarifa);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var tarifa = await _context.Tarifas.FindAsync(id);
            if (tarifa == null) return false;
            _context.Tarifas.Remove(tarifa);
            return await _context.SaveChangesAsync() > 0;
        }
    }

    public class VehiculoRepository : IVehiculoRepository
    {
        private readonly ParqueosDbContext _context;

        public VehiculoRepository(ParqueosDbContext context)
        {
            _context = context;
        }

        public async Task<List<Vehiculo>> ObtenerTodosAsync()
        {
            return await _context.Vehiculos
                .Include(v => v.Cliente)
                .Include(v => v.TipoVehiculo)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Vehiculo?> ObtenerPorIdAsync(int id)
        {
            return await _context.Vehiculos
                .Include(v => v.Cliente)
                .Include(v => v.TipoVehiculo)
                .FirstOrDefaultAsync(v => v.VehiculoId == id);
        }

        public async Task<Vehiculo?> ObtenerPorPlacaAsync(string placa)
        {
            return await _context.Vehiculos
                .Include(v => v.Cliente)
                .Include(v => v.TipoVehiculo)
                .FirstOrDefaultAsync(v => v.Placa == placa);
        }

        public async Task<Vehiculo> CrearAsync(Vehiculo vehiculo)
        {
            _context.Vehiculos.Add(vehiculo);
            await _context.SaveChangesAsync();
            return vehiculo;
        }

        public async Task<bool> ActualizarAsync(Vehiculo vehiculo)
        {
            _context.Vehiculos.Update(vehiculo);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var vehiculo = await _context.Vehiculos.FindAsync(id);
            if (vehiculo == null) return false;
            _context.Vehiculos.Remove(vehiculo);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExistePlacaAsync(string placa, int? vehiculoIdExcluir = null)
        {
            return await _context.Vehiculos.AnyAsync(v => v.Placa == placa && (!vehiculoIdExcluir.HasValue || v.VehiculoId != vehiculoIdExcluir.Value));
        }
    }

    public class IngresoVehiculoRepository : IIngresoVehiculoRepository
    {
        private readonly ParqueosDbContext _context;

        public IngresoVehiculoRepository(ParqueosDbContext context)
        {
            _context = context;
        }

        public async Task<List<IngresoVehiculo>> ObtenerTodosAsync()
        {
            return await _context.IngresosVehiculo
                .Include(i => i.Vehiculo).ThenInclude(v => v!.Cliente)
                .Include(i => i.Vehiculo).ThenInclude(v => v!.TipoVehiculo)
                .Include(i => i.Espacio).ThenInclude(e => e!.Parqueo)
                .OrderByDescending(i => i.FechaIngreso)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<IngresoVehiculo>> ObtenerActivosAsync()
        {
            return await _context.IngresosVehiculo
                .Include(i => i.Vehiculo).ThenInclude(v => v!.Cliente)
                .Include(i => i.Vehiculo).ThenInclude(v => v!.TipoVehiculo)
                .Include(i => i.Espacio).ThenInclude(e => e!.Parqueo)
                .Where(i => i.Estado == "ACTIVO")
                .OrderByDescending(i => i.FechaIngreso)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IngresoVehiculo?> ObtenerPorIdAsync(int id)
        {
            return await _context.IngresosVehiculo
                .Include(i => i.Vehiculo).ThenInclude(v => v!.Cliente)
                .Include(i => i.Vehiculo).ThenInclude(v => v!.TipoVehiculo)
                .Include(i => i.Espacio).ThenInclude(e => e!.Parqueo)
                .FirstOrDefaultAsync(i => i.IngresoId == id);
        }

        public async Task<IngresoVehiculo?> ObtenerActivoPorVehiculoIdAsync(int vehiculoId)
        {
            return await _context.IngresosVehiculo
                .FirstOrDefaultAsync(i => i.VehiculoId == vehiculoId && i.Estado == "ACTIVO");
        }

        public async Task<IngresoVehiculo> CrearAsync(IngresoVehiculo ingreso)
        {
            _context.IngresosVehiculo.Add(ingreso);
            await _context.SaveChangesAsync();
            return ingreso;
        }

        public async Task<bool> ActualizarAsync(IngresoVehiculo ingreso)
        {
            _context.IngresosVehiculo.Update(ingreso);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<int> ContarIngresadosHoyAsync()
        {
            var hoy = DateTime.Today;
            return await _context.IngresosVehiculo
                .Where(i => i.FechaIngreso >= hoy)
                .CountAsync();
        }
    }

    public class FacturaRepository : IFacturaRepository
    {
        private readonly ParqueosDbContext _context;

        public FacturaRepository(ParqueosDbContext context)
        {
            _context = context;
        }

        public async Task<List<Factura>> ObtenerTodosAsync()
        {
            return await _context.Facturas
                .Include(f => f.Ingreso).ThenInclude(i => i!.Vehiculo).ThenInclude(v => v!.Cliente)
                .Include(f => f.Ingreso).ThenInclude(i => i!.Vehiculo).ThenInclude(v => v!.TipoVehiculo)
                .Include(f => f.Ingreso).ThenInclude(i => i!.Espacio)
                .OrderByDescending(f => f.FechaFactura)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Factura?> ObtenerPorIdAsync(int id)
        {
            return await _context.Facturas
                .Include(f => f.Ingreso).ThenInclude(i => i!.Vehiculo).ThenInclude(v => v!.Cliente)
                .Include(f => f.Ingreso).ThenInclude(i => i!.Vehiculo).ThenInclude(v => v!.TipoVehiculo)
                .Include(f => f.Ingreso).ThenInclude(i => i!.Espacio)
                .FirstOrDefaultAsync(f => f.FacturaId == id);
        }

        public async Task<Factura?> ObtenerPorIngresoIdAsync(int ingresoId)
        {
            return await _context.Facturas
                .Include(f => f.Ingreso)
                .FirstOrDefaultAsync(f => f.IngresoId == ingresoId);
        }

        public async Task<Factura> CrearAsync(Factura factura)
        {
            _context.Facturas.Add(factura);
            await _context.SaveChangesAsync();
            return factura;
        }

        public async Task<decimal> ObtenerFacturacionDiariaAsync(DateTime fecha)
        {
            var inicio = fecha.Date;
            var fin = inicio.AddDays(1);
            return await _context.Facturas
                .Where(f => f.FechaFactura >= inicio && f.FechaFactura < fin)
                .SumAsync(f => (decimal?)f.MontoTotal) ?? 0m;
        }

        public async Task<decimal> ObtenerFacturacionMensualAsync(int ano, int mes)
        {
            return await _context.Facturas
                .Where(f => f.FechaFactura.Year == ano && f.FechaFactura.Month == mes)
                .SumAsync(f => (decimal?)f.MontoTotal) ?? 0m;
        }
    }
}
