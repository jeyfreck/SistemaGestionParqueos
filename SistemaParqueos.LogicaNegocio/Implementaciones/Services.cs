using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Dominio.Entidades;
using SistemaParqueos.Dominio.InterfacesAD;
using SistemaParqueos.Dominio.InterfazLN;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.LogicaNegocio.Implementaciones
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _clienteRepo;

        public ClienteService(IClienteRepository clienteRepo)
        {
            _clienteRepo = clienteRepo;
        }

        public async Task<Respuesta<List<ClienteDto>>> ObtenerTodosAsync()
        {
            var lista = await _clienteRepo.ObtenerTodosAsync();
            var dtos = lista.Select(c => MapearDto(c)).ToList();
            return Respuesta<List<ClienteDto>>.Exitoso(dtos);
        }

        public async Task<Respuesta<ClienteDto>> ObtenerPorIdAsync(int id)
        {
            var cliente = await _clienteRepo.ObtenerPorIdAsync(id);
            if (cliente == null)
                return Respuesta<ClienteDto>.Fallido("Cliente no encontrado.");

            return Respuesta<ClienteDto>.Exitoso(MapearDto(cliente));
        }

        public async Task<Respuesta<ClienteDto>> CrearAsync(ClienteDto dto)
        {
            var errores = new List<string>();

            if (string.IsNullOrWhiteSpace(dto.Cedula))
                errores.Add("La cédula es requerida.");

            if (await _clienteRepo.ExisteCedulaAsync(dto.Cedula))
                errores.Add($"La cédula '{dto.Cedula}' ya se encuentra registrada en el sistema.");

            if (errores.Any())
                return Respuesta<ClienteDto>.Fallido("Error de validación al crear cliente.", errores);

            var cliente = new Cliente
            {
                Nombre = dto.Nombre.Trim(),
                Apellidos = dto.Apellidos.Trim(),
                Cedula = dto.Cedula.Trim(),
                Telefono = dto.Telefono?.Trim(),
                Correo = dto.Correo?.Trim(),
                Activo = dto.Activo,
                CreadoEn = DateTime.UtcNow
            };

            var creado = await _clienteRepo.CrearAsync(cliente);
            return Respuesta<ClienteDto>.Exitoso(MapearDto(creado), "Cliente creado con éxito.");
        }

        public async Task<Respuesta<bool>> ActualizarAsync(int id, ClienteDto dto)
        {
            var cliente = await _clienteRepo.ObtenerPorIdAsync(id);
            if (cliente == null)
                return Respuesta<bool>.Fallido("Cliente no encontrado.");

            if (await _clienteRepo.ExisteCedulaAsync(dto.Cedula, id))
                return Respuesta<bool>.Fallido($"La cédula '{dto.Cedula}' ya pertenece a otro cliente.");

            cliente.Nombre = dto.Nombre.Trim();
            cliente.Apellidos = dto.Apellidos.Trim();
            cliente.Cedula = dto.Cedula.Trim();
            cliente.Telefono = dto.Telefono?.Trim();
            cliente.Correo = dto.Correo?.Trim();
            cliente.Activo = dto.Activo;
            cliente.ActualizadoEn = DateTime.UtcNow;

            var ok = await _clienteRepo.ActualizarAsync(cliente);
            return ok
                ? Respuesta<bool>.Exitoso(true, "Cliente actualizado con éxito.")
                : Respuesta<bool>.Fallido("No se pudo actualizar el cliente.");
        }

        public async Task<Respuesta<bool>> EliminarAsync(int id)
        {
            var ok = await _clienteRepo.EliminarAsync(id);
            return ok
                ? Respuesta<bool>.Exitoso(true, "Cliente eliminado con éxito.")
                : Respuesta<bool>.Fallido("No se pudo eliminar el cliente o no fue encontrado.");
        }

        private static ClienteDto MapearDto(Cliente c) => new ClienteDto
        {
            ClienteId = c.ClienteId,
            Nombre = c.Nombre,
            Apellidos = c.Apellidos,
            Cedula = c.Cedula,
            Telefono = c.Telefono,
            Correo = c.Correo,
            Activo = c.Activo
        };
    }

    public class TipoVehiculoService : ITipoVehiculoService
    {
        private readonly ITipoVehiculoRepository _tipoRepo;

        public TipoVehiculoService(ITipoVehiculoRepository tipoRepo)
        {
            _tipoRepo = tipoRepo;
        }

        public async Task<Respuesta<List<TipoVehiculoDto>>> ObtenerTodosAsync()
        {
            var lista = await _tipoRepo.ObtenerTodosAsync();
            var dtos = lista.Select(t => new TipoVehiculoDto
            {
                TipoVehiculoId = t.TipoVehiculoId,
                Descripcion = t.Descripcion,
                Activo = t.Activo
            }).ToList();
            return Respuesta<List<TipoVehiculoDto>>.Exitoso(dtos);
        }

        public async Task<Respuesta<TipoVehiculoDto>> ObtenerPorIdAsync(int id)
        {
            var tipo = await _tipoRepo.ObtenerPorIdAsync(id);
            if (tipo == null) return Respuesta<TipoVehiculoDto>.Fallido("Tipo de vehículo no encontrado.");
            return Respuesta<TipoVehiculoDto>.Exitoso(new TipoVehiculoDto
            {
                TipoVehiculoId = tipo.TipoVehiculoId,
                Descripcion = tipo.Descripcion,
                Activo = tipo.Activo
            });
        }

        public async Task<Respuesta<TipoVehiculoDto>> CrearAsync(TipoVehiculoDto dto)
        {
            var tipo = new TipoVehiculo
            {
                Descripcion = dto.Descripcion.Trim(),
                Activo = dto.Activo,
                CreadoEn = DateTime.UtcNow
            };
            var creado = await _tipoRepo.CrearAsync(tipo);
            return Respuesta<TipoVehiculoDto>.Exitoso(new TipoVehiculoDto
            {
                TipoVehiculoId = creado.TipoVehiculoId,
                Descripcion = creado.Descripcion,
                Activo = creado.Activo
            }, "Tipo de vehículo creado exitosamente.");
        }

        public async Task<Respuesta<bool>> ActualizarAsync(int id, TipoVehiculoDto dto)
        {
            var tipo = await _tipoRepo.ObtenerPorIdAsync(id);
            if (tipo == null) return Respuesta<bool>.Fallido("Tipo de vehículo no encontrado.");

            tipo.Descripcion = dto.Descripcion.Trim();
            tipo.Activo = dto.Activo;
            tipo.ActualizadoEn = DateTime.UtcNow;

            var ok = await _tipoRepo.ActualizarAsync(tipo);
            return ok ? Respuesta<bool>.Exitoso(true, "Tipo de vehículo actualizado.") : Respuesta<bool>.Fallido("No se pudo actualizar.");
        }

        public async Task<Respuesta<bool>> EliminarAsync(int id)
        {
            var ok = await _tipoRepo.EliminarAsync(id);
            return ok ? Respuesta<bool>.Exitoso(true, "Tipo de vehículo eliminado.") : Respuesta<bool>.Fallido("No se pudo eliminar.");
        }
    }

    public class ParqueoService : IParqueoService
    {
        private readonly IParqueoRepository _parqueoRepo;
        private readonly IEspacioParqueoRepository _espacioRepo;

        public ParqueoService(IParqueoRepository parqueoRepo, IEspacioParqueoRepository espacioRepo)
        {
            _parqueoRepo = parqueoRepo;
            _espacioRepo = espacioRepo;
        }

        public async Task<Respuesta<List<ParqueoDto>>> ObtenerTodosAsync()
        {
            var lista = await _parqueoRepo.ObtenerTodosAsync();
            var result = new List<ParqueoDto>();
            foreach (var p in lista)
            {
                var disp = await _espacioRepo.ContarDisponiblesAsync(p.ParqueoId);
                result.Add(new ParqueoDto
                {
                    ParqueoId = p.ParqueoId,
                    NombreParqueo = p.NombreParqueo,
                    Direccion = p.Direccion,
                    Telefono = p.Telefono,
                    CapacidadTotal = p.CapacidadTotal,
                    EspaciosDisponiblesCount = disp,
                    Activo = p.Activo
                });
            }
            return Respuesta<List<ParqueoDto>>.Exitoso(result);
        }

        public async Task<Respuesta<ParqueoDto>> ObtenerPorIdAsync(int id)
        {
            var p = await _parqueoRepo.ObtenerPorIdAsync(id);
            if (p == null) return Respuesta<ParqueoDto>.Fallido("Parqueo no encontrado.");

            var disp = await _espacioRepo.ContarDisponiblesAsync(id);
            return Respuesta<ParqueoDto>.Exitoso(new ParqueoDto
            {
                ParqueoId = p.ParqueoId,
                NombreParqueo = p.NombreParqueo,
                Direccion = p.Direccion,
                Telefono = p.Telefono,
                CapacidadTotal = p.CapacidadTotal,
                EspaciosDisponiblesCount = disp,
                Activo = p.Activo
            });
        }

        public async Task<Respuesta<ParqueoDto>> CrearAsync(ParqueoDto dto)
        {
            if (dto.CapacidadTotal <= 0)
                return Respuesta<ParqueoDto>.Fallido("La capacidad total del parqueo debe ser mayor a cero.");

            var parqueo = new Parqueo
            {
                NombreParqueo = dto.NombreParqueo.Trim(),
                Direccion = dto.Direccion.Trim(),
                Telefono = dto.Telefono?.Trim(),
                CapacidadTotal = dto.CapacidadTotal,
                Activo = dto.Activo,
                CreadoEn = DateTime.UtcNow
            };

            var creado = await _parqueoRepo.CrearAsync(parqueo);
            return Respuesta<ParqueoDto>.Exitoso(new ParqueoDto
            {
                ParqueoId = creado.ParqueoId,
                NombreParqueo = creado.NombreParqueo,
                Direccion = creado.Direccion,
                Telefono = creado.Telefono,
                CapacidadTotal = creado.CapacidadTotal,
                EspaciosDisponiblesCount = 0,
                Activo = creado.Activo
            }, "Parqueo creado con éxito.");
        }

        public async Task<Respuesta<bool>> ActualizarAsync(int id, ParqueoDto dto)
        {
            if (dto.CapacidadTotal <= 0)
                return Respuesta<bool>.Fallido("La capacidad total debe ser mayor a cero.");

            var p = await _parqueoRepo.ObtenerPorIdAsync(id);
            if (p == null) return Respuesta<bool>.Fallido("Parqueo no encontrado.");

            p.NombreParqueo = dto.NombreParqueo.Trim();
            p.Direccion = dto.Direccion.Trim();
            p.Telefono = dto.Telefono?.Trim();
            p.CapacidadTotal = dto.CapacidadTotal;
            p.Activo = dto.Activo;
            p.ActualizadoEn = DateTime.UtcNow;

            var ok = await _parqueoRepo.ActualizarAsync(p);
            return ok ? Respuesta<bool>.Exitoso(true, "Parqueo actualizado.") : Respuesta<bool>.Fallido("No se pudo actualizar el parqueo.");
        }

        public async Task<Respuesta<bool>> EliminarAsync(int id)
        {
            var ok = await _parqueoRepo.EliminarAsync(id);
            return ok ? Respuesta<bool>.Exitoso(true, "Parqueo eliminado.") : Respuesta<bool>.Fallido("No se pudo eliminar.");
        }
    }

    public class EspacioParqueoService : IEspacioParqueoService
    {
        private readonly IEspacioParqueoRepository _espacioRepo;
        private readonly IParqueoRepository _parqueoRepo;

        public EspacioParqueoService(IEspacioParqueoRepository espacioRepo, IParqueoRepository parqueoRepo)
        {
            _espacioRepo = espacioRepo;
            _parqueoRepo = parqueoRepo;
        }

        public async Task<Respuesta<List<EspacioParqueoDto>>> ObtenerTodosAsync()
        {
            var lista = await _espacioRepo.ObtenerTodosAsync();
            return Respuesta<List<EspacioParqueoDto>>.Exitoso(lista.Select(e => Mapear(e)).ToList());
        }

        public async Task<Respuesta<List<EspacioParqueoDto>>> ObtenerPorParqueoIdAsync(int parqueoId)
        {
            var lista = await _espacioRepo.ObtenerPorParqueoIdAsync(parqueoId);
            return Respuesta<List<EspacioParqueoDto>>.Exitoso(lista.Select(e => Mapear(e)).ToList());
        }

        public async Task<Respuesta<EspacioParqueoDto>> ObtenerPorIdAsync(int id)
        {
            var e = await _espacioRepo.ObtenerPorIdAsync(id);
            if (e == null) return Respuesta<EspacioParqueoDto>.Fallido("Espacio no encontrado.");
            return Respuesta<EspacioParqueoDto>.Exitoso(Mapear(e));
        }

        public async Task<Respuesta<EspacioParqueoDto>> CrearAsync(EspacioParqueoDto dto)
        {
            var parqueo = await _parqueoRepo.ObtenerPorIdAsync(dto.ParqueoId);
            if (parqueo == null)
                return Respuesta<EspacioParqueoDto>.Fallido("El parqueo especificado no existe.");

            if (await _espacioRepo.ExisteNumeroEspacioAsync(dto.ParqueoId, dto.NumeroEspacio))
                return Respuesta<EspacioParqueoDto>.Fallido($"El número de espacio '{dto.NumeroEspacio}' ya existe en este parqueo.");

            var espacio = new EspacioParqueo
            {
                ParqueoId = dto.ParqueoId,
                NumeroEspacio = dto.NumeroEspacio.Trim(),
                Disponible = dto.Disponible,
                Activo = dto.Activo,
                CreadoEn = DateTime.UtcNow
            };

            var creado = await _espacioRepo.CrearAsync(espacio);
            return Respuesta<EspacioParqueoDto>.Exitoso(Mapear(creado), "Espacio creado exitosamente.");
        }

        public async Task<Respuesta<bool>> ActualizarAsync(int id, EspacioParqueoDto dto)
        {
            var e = await _espacioRepo.ObtenerPorIdAsync(id);
            if (e == null) return Respuesta<bool>.Fallido("Espacio no encontrado.");

            if (await _espacioRepo.ExisteNumeroEspacioAsync(dto.ParqueoId, dto.NumeroEspacio, id))
                return Respuesta<bool>.Fallido($"El número de espacio '{dto.NumeroEspacio}' ya pertenece a otro espacio en este parqueo.");

            e.ParqueoId = dto.ParqueoId;
            e.NumeroEspacio = dto.NumeroEspacio.Trim();
            e.Disponible = dto.Disponible;
            e.Activo = dto.Activo;
            e.ActualizadoEn = DateTime.UtcNow;

            var ok = await _espacioRepo.ActualizarAsync(e);
            return ok ? Respuesta<bool>.Exitoso(true, "Espacio actualizado.") : Respuesta<bool>.Fallido("No se pudo actualizar.");
        }

        public async Task<Respuesta<bool>> EliminarAsync(int id)
        {
            var ok = await _espacioRepo.EliminarAsync(id);
            return ok ? Respuesta<bool>.Exitoso(true, "Espacio eliminado.") : Respuesta<bool>.Fallido("No se pudo eliminar.");
        }

        private static EspacioParqueoDto Mapear(EspacioParqueo e) => new EspacioParqueoDto
        {
            EspacioId = e.EspacioId,
            ParqueoId = e.ParqueoId,
            NombreParqueo = e.Parqueo?.NombreParqueo,
            NumeroEspacio = e.NumeroEspacio,
            Disponible = e.Disponible,
            Activo = e.Activo
        };
    }

    public class TarifaService : ITarifaService
    {
        private readonly ITarifaRepository _tarifaRepo;
        private readonly ITipoVehiculoRepository _tipoRepo;

        public TarifaService(ITarifaRepository tarifaRepo, ITipoVehiculoRepository tipoRepo)
        {
            _tarifaRepo = tarifaRepo;
            _tipoRepo = tipoRepo;
        }

        public async Task<Respuesta<List<TarifaDto>>> ObtenerTodosAsync()
        {
            var lista = await _tarifaRepo.ObtenerTodosAsync();
            return Respuesta<List<TarifaDto>>.Exitoso(lista.Select(t => Mapear(t)).ToList());
        }

        public async Task<Respuesta<TarifaDto>> ObtenerPorIdAsync(int id)
        {
            var t = await _tarifaRepo.ObtenerPorIdAsync(id);
            if (t == null) return Respuesta<TarifaDto>.Fallido("Tarifa no encontrada.");
            return Respuesta<TarifaDto>.Exitoso(Mapear(t));
        }

        public async Task<Respuesta<TarifaDto>> CrearAsync(TarifaDto dto)
        {
            if (dto.MontoHora <= 0)
                return Respuesta<TarifaDto>.Fallido("El monto por hora debe ser mayor a cero.");

            var tipo = await _tipoRepo.ObtenerPorIdAsync(dto.TipoVehiculoId);
            if (tipo == null)
                return Respuesta<TarifaDto>.Fallido("El tipo de vehículo no existe.");

            var tarifa = new Tarifa
            {
                TipoVehiculoId = dto.TipoVehiculoId,
                Descripcion = dto.Descripcion.Trim(),
                MontoHora = dto.MontoHora,
                Activo = dto.Activo,
                CreadoEn = DateTime.UtcNow
            };

            var creada = await _tarifaRepo.CrearAsync(tarifa);
            return Respuesta<TarifaDto>.Exitoso(Mapear(creada), "Tarifa creada con éxito.");
        }

        public async Task<Respuesta<bool>> ActualizarAsync(int id, TarifaDto dto)
        {
            if (dto.MontoHora <= 0)
                return Respuesta<bool>.Fallido("El monto por hora debe ser mayor a cero.");

            var t = await _tarifaRepo.ObtenerPorIdAsync(id);
            if (t == null) return Respuesta<bool>.Fallido("Tarifa no encontrada.");

            t.TipoVehiculoId = dto.TipoVehiculoId;
            t.Descripcion = dto.Descripcion.Trim();
            t.MontoHora = dto.MontoHora;
            t.Activo = dto.Activo;
            t.ActualizadoEn = DateTime.UtcNow;

            var ok = await _tarifaRepo.ActualizarAsync(t);
            return ok ? Respuesta<bool>.Exitoso(true, "Tarifa actualizada.") : Respuesta<bool>.Fallido("No se pudo actualizar.");
        }

        public async Task<Respuesta<bool>> EliminarAsync(int id)
        {
            var ok = await _tarifaRepo.EliminarAsync(id);
            return ok ? Respuesta<bool>.Exitoso(true, "Tarifa eliminada.") : Respuesta<bool>.Fallido("No se pudo eliminar.");
        }

        private static TarifaDto Mapear(Tarifa t) => new TarifaDto
        {
            TarifaId = t.TarifaId,
            TipoVehiculoId = t.TipoVehiculoId,
            DescripcionTipoVehiculo = t.TipoVehiculo?.Descripcion,
            Descripcion = t.Descripcion,
            MontoHora = t.MontoHora,
            Activo = t.Activo
        };
    }

    public class VehiculoService : IVehiculoService
    {
        private readonly IVehiculoRepository _vehiculoRepo;
        private readonly IClienteRepository _clienteRepo;
        private readonly ITipoVehiculoRepository _tipoRepo;

        public VehiculoService(IVehiculoRepository vehiculoRepo, IClienteRepository clienteRepo, ITipoVehiculoRepository tipoRepo)
        {
            _vehiculoRepo = vehiculoRepo;
            _clienteRepo = clienteRepo;
            _tipoRepo = tipoRepo;
        }

        public async Task<Respuesta<List<VehiculoDto>>> ObtenerTodosAsync()
        {
            var lista = await _vehiculoRepo.ObtenerTodosAsync();
            return Respuesta<List<VehiculoDto>>.Exitoso(lista.Select(v => Mapear(v)).ToList());
        }

        public async Task<Respuesta<VehiculoDto>> ObtenerPorIdAsync(int id)
        {
            var v = await _vehiculoRepo.ObtenerPorIdAsync(id);
            if (v == null) return Respuesta<VehiculoDto>.Fallido("Vehículo no encontrado.");
            return Respuesta<VehiculoDto>.Exitoso(Mapear(v));
        }

        public async Task<Respuesta<VehiculoDto>> CrearAsync(VehiculoDto dto)
        {
            var errores = new List<string>();

            if (string.IsNullOrWhiteSpace(dto.Placa))
                errores.Add("La placa del vehículo es obligatoria.");

            var cliente = await _clienteRepo.ObtenerPorIdAsync(dto.ClienteId);
            if (cliente == null)
                errores.Add("El cliente es obligatorio y debe ser un registro válido.");

            var tipo = await _tipoRepo.ObtenerPorIdAsync(dto.TipoVehiculoId);
            if (tipo == null)
                errores.Add("El tipo de vehículo es obligatorio y debe existir.");

            if (await _vehiculoRepo.ExistePlacaAsync(dto.Placa))
                errores.Add($"La placa '{dto.Placa}' ya se encuentra registrada en el sistema.");

            if (errores.Any())
                return Respuesta<VehiculoDto>.Fallido("Error de validación en vehículo.", errores);

            var v = new Vehiculo
            {
                ClienteId = dto.ClienteId,
                TipoVehiculoId = dto.TipoVehiculoId,
                Placa = dto.Placa.Trim().ToUpper(),
                Marca = dto.Marca.Trim(),
                Modelo = dto.Modelo?.Trim(),
                Color = dto.Color?.Trim(),
                Activo = dto.Activo,
                CreadoEn = DateTime.UtcNow
            };

            var creado = await _vehiculoRepo.CrearAsync(v);
            return Respuesta<VehiculoDto>.Exitoso(Mapear(creado), "Vehículo registrado exitosamente.");
        }

        public async Task<Respuesta<bool>> ActualizarAsync(int id, VehiculoDto dto)
        {
            var v = await _vehiculoRepo.ObtenerPorIdAsync(id);
            if (v == null) return Respuesta<bool>.Fallido("Vehículo no encontrado.");

            if (await _vehiculoRepo.ExistePlacaAsync(dto.Placa, id))
                return Respuesta<bool>.Fallido($"La placa '{dto.Placa}' ya pertenece a otro vehículo.");

            v.ClienteId = dto.ClienteId;
            v.TipoVehiculoId = dto.TipoVehiculoId;
            v.Placa = dto.Placa.Trim().ToUpper();
            v.Marca = dto.Marca.Trim();
            v.Modelo = dto.Modelo?.Trim();
            v.Color = dto.Color?.Trim();
            v.Activo = dto.Activo;
            v.ActualizadoEn = DateTime.UtcNow;

            var ok = await _vehiculoRepo.ActualizarAsync(v);
            return ok ? Respuesta<bool>.Exitoso(true, "Vehículo actualizado.") : Respuesta<bool>.Fallido("No se pudo actualizar.");
        }

        public async Task<Respuesta<bool>> EliminarAsync(int id)
        {
            var ok = await _vehiculoRepo.EliminarAsync(id);
            return ok ? Respuesta<bool>.Exitoso(true, "Vehículo eliminado.") : Respuesta<bool>.Fallido("No se pudo eliminar.");
        }

        private static VehiculoDto Mapear(Vehiculo v) => new VehiculoDto
        {
            VehiculoId = v.VehiculoId,
            ClienteId = v.ClienteId,
            NombreCliente = v.Cliente != null ? $"{v.Cliente.Nombre} {v.Cliente.Apellidos}" : null,
            TipoVehiculoId = v.TipoVehiculoId,
            DescripcionTipoVehiculo = v.TipoVehiculo?.Descripcion,
            Placa = v.Placa,
            Marca = v.Marca,
            Modelo = v.Modelo,
            Color = v.Color,
            Activo = v.Activo
        };
    }

    public class IngresoVehiculoService : IIngresoVehiculoService
    {
        private readonly IIngresoVehiculoRepository _ingresoRepo;
        private readonly IVehiculoRepository _vehiculoRepo;
        private readonly IEspacioParqueoRepository _espacioRepo;
        private readonly ITarifaRepository _tarifaRepo;
        private readonly IFacturaRepository _facturaRepo;

        public IngresoVehiculoService(
            IIngresoVehiculoRepository ingresoRepo,
            IVehiculoRepository vehiculoRepo,
            IEspacioParqueoRepository espacioRepo,
            ITarifaRepository tarifaRepo,
            IFacturaRepository facturaRepo)
        {
            _ingresoRepo = ingresoRepo;
            _vehiculoRepo = vehiculoRepo;
            _espacioRepo = espacioRepo;
            _tarifaRepo = tarifaRepo;
            _facturaRepo = facturaRepo;
        }

        public async Task<Respuesta<List<IngresoVehiculoDto>>> ObtenerTodosAsync()
        {
            var lista = await _ingresoRepo.ObtenerTodosAsync();
            var dtos = new List<IngresoVehiculoDto>();
            foreach (var i in lista)
            {
                dtos.Add(await MapearDtoAsync(i));
            }
            return Respuesta<List<IngresoVehiculoDto>>.Exitoso(dtos);
        }

        public async Task<Respuesta<List<IngresoVehiculoDto>>> ObtenerActivosAsync()
        {
            var lista = await _ingresoRepo.ObtenerActivosAsync();
            var dtos = new List<IngresoVehiculoDto>();
            foreach (var i in lista)
            {
                dtos.Add(await MapearDtoAsync(i));
            }
            return Respuesta<List<IngresoVehiculoDto>>.Exitoso(dtos);
        }

        public async Task<Respuesta<IngresoVehiculoDto>> ObtenerPorIdAsync(int id)
        {
            var i = await _ingresoRepo.ObtenerPorIdAsync(id);
            if (i == null) return Respuesta<IngresoVehiculoDto>.Fallido("Ingreso no encontrado.");
            return Respuesta<IngresoVehiculoDto>.Exitoso(await MapearDtoAsync(i));
        }

        public async Task<Respuesta<IngresoVehiculoDto>> RegistrarIngresoAsync(RegistrarIngresoDto dto)
        {
            var vehiculo = await _vehiculoRepo.ObtenerPorIdAsync(dto.VehiculoId);
            if (vehiculo == null)
                return Respuesta<IngresoVehiculoDto>.Fallido("El vehículo especificado no existe.");

            var ingresoActivo = await _ingresoRepo.ObtenerActivoPorVehiculoIdAsync(dto.VehiculoId);
            if (ingresoActivo != null)
                return Respuesta<IngresoVehiculoDto>.Fallido($"El vehículo con placa '{vehiculo.Placa}' ya cuenta con un ingreso activo registrado en el espacio {ingresoActivo.Espacio?.NumeroEspacio}.");

            var espacio = await _espacioRepo.ObtenerPorIdAsync(dto.EspacioId);
            if (espacio == null)
                return Respuesta<IngresoVehiculoDto>.Fallido("El espacio de parqueo no existe.");

            if (!espacio.Disponible)
                return Respuesta<IngresoVehiculoDto>.Fallido($"El espacio {espacio.NumeroEspacio} no se encuentra disponible actualmente.");

            // Registrar ingreso
            var nuevoIngreso = new IngresoVehiculo
            {
                VehiculoId = dto.VehiculoId,
                EspacioId = dto.EspacioId,
                FechaIngreso = DateTime.UtcNow,
                Estado = "ACTIVO",
                CreadoEn = DateTime.UtcNow
            };

            // Marcar espacio como ocupado
            espacio.Disponible = false;
            espacio.ActualizadoEn = DateTime.UtcNow;
            await _espacioRepo.ActualizarAsync(espacio);

            var creado = await _ingresoRepo.CrearAsync(nuevoIngreso);
            var reloaded = await _ingresoRepo.ObtenerPorIdAsync(creado.IngresoId);

            return Respuesta<IngresoVehiculoDto>.Exitoso(await MapearDtoAsync(reloaded!), "Ingreso de vehículo registrado con éxito.");
        }

        public async Task<Respuesta<FacturaDto>> RegistrarSalidaAsync(RegistrarSalidaDto dto)
        {
            var ingreso = await _ingresoRepo.ObtenerPorIdAsync(dto.IngresoId);
            if (ingreso == null)
                return Respuesta<FacturaDto>.Fallido("Registro de ingreso no encontrado.");

            if (ingreso.Estado != "ACTIVO")
                return Respuesta<FacturaDto>.Fallido("Este ingreso ya fue finalizado previamente.");

            var fechaSalida = DateTime.UtcNow;
            ingreso.FechaSalida = fechaSalida;
            ingreso.Estado = "FINALIZADO";
            ingreso.ActualizadoEn = fechaSalida;

            // Calcular horas transcurridas
            var duracion = fechaSalida - ingreso.FechaIngreso;
            decimal horasCobradas = Math.Max(1.0m, (decimal)Math.Ceiling(duracion.TotalHours));

            // Buscar tarifa por tipo de vehículo
            var tipoVehiculoId = ingreso.Vehiculo?.TipoVehiculoId ?? 1;
            var tarifa = await _tarifaRepo.ObtenerPorTipoVehiculoAsync(tipoVehiculoId);
            decimal montoHora = tarifa?.MontoHora ?? 1500m;
            decimal montoTotal = Math.Max(0m, horasCobradas * montoHora);

            // Generar factura
            var factura = new Factura
            {
                IngresoId = ingreso.IngresoId,
                FechaFactura = fechaSalida,
                HorasCobradas = horasCobradas,
                MontoTotal = montoTotal,
                CreadoEn = fechaSalida
            };

            var facturaCreada = await _facturaRepo.CrearAsync(factura);

            // Liberar espacio de parqueo
            if (ingreso.Espacio != null)
            {
                ingreso.Espacio.Disponible = true;
                ingreso.Espacio.ActualizadoEn = fechaSalida;
                await _espacioRepo.ActualizarAsync(ingreso.Espacio);
            }

            await _ingresoRepo.ActualizarAsync(ingreso);

            var cliente = ingreso.Vehiculo?.Cliente;
            var facturaDto = new FacturaDto
            {
                FacturaId = facturaCreada.FacturaId,
                IngresoId = ingreso.IngresoId,
                Placa = ingreso.Vehiculo?.Placa ?? string.Empty,
                NombreCliente = cliente != null ? $"{cliente.Nombre} {cliente.Apellidos}" : "Cliente General",
                CedulaCliente = cliente?.Cedula ?? string.Empty,
                NumeroEspacio = ingreso.Espacio?.NumeroEspacio ?? string.Empty,
                TipoVehiculo = ingreso.Vehiculo?.TipoVehiculo?.Descripcion ?? "General",
                FechaIngreso = ingreso.FechaIngreso,
                FechaSalida = fechaSalida,
                FechaFactura = facturaCreada.FechaFactura,
                HorasCobradas = horasCobradas,
                MontoTotal = montoTotal
            };

            return Respuesta<FacturaDto>.Exitoso(facturaDto, "Salida registrada y factura generada con éxito.");
        }

        private async Task<IngresoVehiculoDto> MapearDtoAsync(IngresoVehiculo i)
        {
            decimal? horas = null;
            decimal? monto = null;

            if (i.Vehiculo != null)
            {
                var fechaFin = i.FechaSalida ?? DateTime.UtcNow;
                var duracion = fechaFin - i.FechaIngreso;
                horas = Math.Max(1.0m, (decimal)Math.Ceiling(duracion.TotalHours));
                var tarifa = await _tarifaRepo.ObtenerPorTipoVehiculoAsync(i.Vehiculo.TipoVehiculoId);
                monto = horas * (tarifa?.MontoHora ?? 1500m);
            }

            return new IngresoVehiculoDto
            {
                IngresoId = i.IngresoId,
                VehiculoId = i.VehiculoId,
                Placa = i.Vehiculo?.Placa ?? string.Empty,
                MarcaModelo = i.Vehiculo != null ? $"{i.Vehiculo.Marca} {i.Vehiculo.Modelo}".Trim() : string.Empty,
                NombreCliente = i.Vehiculo?.Cliente != null ? $"{i.Vehiculo.Cliente.Nombre} {i.Vehiculo.Cliente.Apellidos}" : string.Empty,
                EspacioId = i.EspacioId,
                NumeroEspacio = i.Espacio?.NumeroEspacio ?? string.Empty,
                NombreParqueo = i.Espacio?.Parqueo?.NombreParqueo ?? string.Empty,
                FechaIngreso = i.FechaIngreso,
                FechaSalida = i.FechaSalida,
                Estado = i.Estado,
                HorasCalculadas = horas,
                MontoCalculado = monto
            };
        }
    }

    public class FacturaService : IFacturaService
    {
        private readonly IFacturaRepository _facturaRepo;

        public FacturaService(IFacturaRepository facturaRepo)
        {
            _facturaRepo = facturaRepo;
        }

        public async Task<Respuesta<List<FacturaDto>>> ObtenerTodosAsync()
        {
            var lista = await _facturaRepo.ObtenerTodosAsync();
            var dtos = lista.Select(f => Mapear(f)).ToList();
            return Respuesta<List<FacturaDto>>.Exitoso(dtos);
        }

        public async Task<Respuesta<FacturaDto>> ObtenerPorIdAsync(int id)
        {
            var f = await _facturaRepo.ObtenerPorIdAsync(id);
            if (f == null) return Respuesta<FacturaDto>.Fallido("Factura no encontrada.");
            return Respuesta<FacturaDto>.Exitoso(Mapear(f));
        }

        private static FacturaDto Mapear(Factura f)
        {
            var ing = f.Ingreso;
            var veh = ing?.Vehiculo;
            var cli = veh?.Cliente;

            return new FacturaDto
            {
                FacturaId = f.FacturaId,
                IngresoId = f.IngresoId,
                Placa = veh?.Placa ?? string.Empty,
                NombreCliente = cli != null ? $"{cli.Nombre} {cli.Apellidos}" : "Cliente General",
                CedulaCliente = cli?.Cedula ?? string.Empty,
                NumeroEspacio = ing?.Espacio?.NumeroEspacio ?? string.Empty,
                TipoVehiculo = veh?.TipoVehiculo?.Descripcion ?? "Vehículo",
                FechaIngreso = ing?.FechaIngreso ?? f.FechaFactura,
                FechaSalida = ing?.FechaSalida ?? f.FechaFactura,
                FechaFactura = f.FechaFactura,
                HorasCobradas = f.HorasCobradas,
                MontoTotal = f.MontoTotal
            };
        }
    }

    public class DashboardService : IDashboardService
    {
        private readonly IIngresoVehiculoRepository _ingresoRepo;
        private readonly IEspacioParqueoRepository _espacioRepo;
        private readonly IFacturaRepository _facturaRepo;

        public DashboardService(
            IIngresoVehiculoRepository ingresoRepo,
            IEspacioParqueoRepository espacioRepo,
            IFacturaRepository facturaRepo)
        {
            _ingresoRepo = ingresoRepo;
            _espacioRepo = espacioRepo;
            _facturaRepo = facturaRepo;
        }

        public async Task<Respuesta<DashboardDto>> ObtenerResumenAsync()
        {
            var hoy = DateTime.Today;
            var vehiculosHoy = await _ingresoRepo.ContarIngresadosHoyAsync();
            var disponibles = await _espacioRepo.ContarDisponiblesAsync();
            var totalEspacios = await _espacioRepo.ContarTotalAsync();
            var factDiaria = await _facturaRepo.ObtenerFacturacionDiariaAsync(hoy);
            var factMensual = await _facturaRepo.ObtenerFacturacionMensualAsync(hoy.Year, hoy.Month);

            var activos = await _ingresoRepo.ObtenerActivosAsync();
            var recientes = activos.Take(5).Select(i => new IngresoVehiculoDto
            {
                IngresoId = i.IngresoId,
                VehiculoId = i.VehiculoId,
                Placa = i.Vehiculo?.Placa ?? string.Empty,
                MarcaModelo = i.Vehiculo != null ? $"{i.Vehiculo.Marca} {i.Vehiculo.Modelo}".Trim() : string.Empty,
                NombreCliente = i.Vehiculo?.Cliente != null ? $"{i.Vehiculo.Cliente.Nombre} {i.Vehiculo.Cliente.Apellidos}" : string.Empty,
                EspacioId = i.EspacioId,
                NumeroEspacio = i.Espacio?.NumeroEspacio ?? string.Empty,
                NombreParqueo = i.Espacio?.Parqueo?.NombreParqueo ?? string.Empty,
                FechaIngreso = i.FechaIngreso,
                Estado = i.Estado
            }).ToList();

            var dto = new DashboardDto
            {
                VehiculosIngresadosHoy = vehiculosHoy,
                EspaciosDisponibles = disponibles,
                TotalEspacios = totalEspacios,
                FacturacionDiaria = factDiaria,
                FacturacionMensual = factMensual,
                IngresosRecientes = recientes
            };

            return Respuesta<DashboardDto>.Exitoso(dto);
        }
    }

    public class AuthService : IAuthService
    {
        public Task<Respuesta<AuthResponseDto>> LoginAsync(LoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Usuario) || string.IsNullOrWhiteSpace(dto.Password))
                return Task.FromResult(Respuesta<AuthResponseDto>.Fallido("El usuario y la contraseña son obligatorios."));

            // Mock authentication token generation for demo/laboratory
            var tokenStr = $"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxMjM0NTY3ODkwIiwibmFtZSI6IkFkbWluaXN0cmFkb3IiLCJyb2xlIjoiQWRtaW4iLCJpYXQiOjE1MTYyMzkwMjJ9.mock_jwt_token_{Guid.NewGuid():N}";

            var res = new AuthResponseDto
            {
                Token = tokenStr,
                Usuario = dto.Usuario,
                NombreCompleto = "Administrador del Sistema"
            };

            return Task.FromResult(Respuesta<AuthResponseDto>.Exitoso(res, "Inicio de sesión exitoso."));
        }
    }
}
