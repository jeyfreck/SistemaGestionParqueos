using Microsoft.AspNetCore.Mvc;
using SistemaParqueos.Dominio.DTO;
using SistemaParqueos.Dominio.InterfazLN;
using SistemaParqueos.Utilitarios;

namespace SistemaParqueos.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<ActionResult<Respuesta<AuthResponseDto>>> Login([FromBody] LoginDto dto)
        {
            var res = await _authService.LoginAsync(dto);
            if (!res.Exito) return BadRequest(res);
            return Ok(res);
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        private readonly IClienteService _service;

        public ClienteController(IClienteService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<Respuesta<List<ClienteDto>>>> ObtenerTodos()
        {
            var res = await _service.ObtenerTodosAsync();
            return Ok(res);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Respuesta<ClienteDto>>> ObtenerPorId(int id)
        {
            var res = await _service.ObtenerPorIdAsync(id);
            if (!res.Exito) return NotFound(res);
            return Ok(res);
        }

        [HttpPost]
        public async Task<ActionResult<Respuesta<ClienteDto>>> Crear([FromBody] ClienteDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errores = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(Respuesta<ClienteDto>.Fallido("Datos de cliente inválidos.", errores));
            }
            var res = await _service.CrearAsync(dto);
            if (!res.Exito) return BadRequest(res);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = res.Datos?.ClienteId }, res);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<Respuesta<bool>>> Actualizar(int id, [FromBody] ClienteDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errores = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return BadRequest(Respuesta<bool>.Fallido("Datos inválidos.", errores));
            }
            var res = await _service.ActualizarAsync(id, dto);
            if (!res.Exito) return BadRequest(res);
            return Ok(res);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Respuesta<bool>>> Eliminar(int id)
        {
            var res = await _service.EliminarAsync(id);
            if (!res.Exito) return BadRequest(res);
            return Ok(res);
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class TipoVehiculoController : ControllerBase
    {
        private readonly ITipoVehiculoService _service;

        public TipoVehiculoController(ITipoVehiculoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<Respuesta<List<TipoVehiculoDto>>>> ObtenerTodos()
        {
            return Ok(await _service.ObtenerTodosAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Respuesta<TipoVehiculoDto>>> ObtenerPorId(int id)
        {
            var res = await _service.ObtenerPorIdAsync(id);
            if (!res.Exito) return NotFound(res);
            return Ok(res);
        }

        [HttpPost]
        public async Task<ActionResult<Respuesta<TipoVehiculoDto>>> Crear([FromBody] TipoVehiculoDto dto)
        {
            var res = await _service.CrearAsync(dto);
            if (!res.Exito) return BadRequest(res);
            return Ok(res);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<Respuesta<bool>>> Actualizar(int id, [FromBody] TipoVehiculoDto dto)
        {
            var res = await _service.ActualizarAsync(id, dto);
            if (!res.Exito) return BadRequest(res);
            return Ok(res);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Respuesta<bool>>> Eliminar(int id)
        {
            var res = await _service.EliminarAsync(id);
            if (!res.Exito) return BadRequest(res);
            return Ok(res);
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class ParqueoController : ControllerBase
    {
        private readonly IParqueoService _service;

        public ParqueoController(IParqueoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<Respuesta<List<ParqueoDto>>>> ObtenerTodos()
        {
            return Ok(await _service.ObtenerTodosAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Respuesta<ParqueoDto>>> ObtenerPorId(int id)
        {
            var res = await _service.ObtenerPorIdAsync(id);
            if (!res.Exito) return NotFound(res);
            return Ok(res);
        }

        [HttpPost]
        public async Task<ActionResult<Respuesta<ParqueoDto>>> Crear([FromBody] ParqueoDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(Respuesta<ParqueoDto>.Fallido("Datos de parqueo inválidos."));
            var res = await _service.CrearAsync(dto);
            if (!res.Exito) return BadRequest(res);
            return Ok(res);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<Respuesta<bool>>> Actualizar(int id, [FromBody] ParqueoDto dto)
        {
            var res = await _service.ActualizarAsync(id, dto);
            if (!res.Exito) return BadRequest(res);
            return Ok(res);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Respuesta<bool>>> Eliminar(int id)
        {
            var res = await _service.EliminarAsync(id);
            if (!res.Exito) return BadRequest(res);
            return Ok(res);
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class EspacioParqueoController : ControllerBase
    {
        private readonly IEspacioParqueoService _service;

        public EspacioParqueoController(IEspacioParqueoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<Respuesta<List<EspacioParqueoDto>>>> ObtenerTodos()
        {
            return Ok(await _service.ObtenerTodosAsync());
        }

        [HttpGet("parqueo/{parqueoId:int}")]
        public async Task<ActionResult<Respuesta<List<EspacioParqueoDto>>>> ObtenerPorParqueo(int parqueoId)
        {
            return Ok(await _service.ObtenerPorParqueoIdAsync(parqueoId));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Respuesta<EspacioParqueoDto>>> ObtenerPorId(int id)
        {
            var res = await _service.ObtenerPorIdAsync(id);
            if (!res.Exito) return NotFound(res);
            return Ok(res);
        }

        [HttpPost]
        public async Task<ActionResult<Respuesta<EspacioParqueoDto>>> Crear([FromBody] EspacioParqueoDto dto)
        {
            var res = await _service.CrearAsync(dto);
            if (!res.Exito) return BadRequest(res);
            return Ok(res);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<Respuesta<bool>>> Actualizar(int id, [FromBody] EspacioParqueoDto dto)
        {
            var res = await _service.ActualizarAsync(id, dto);
            if (!res.Exito) return BadRequest(res);
            return Ok(res);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Respuesta<bool>>> Eliminar(int id)
        {
            var res = await _service.EliminarAsync(id);
            if (!res.Exito) return BadRequest(res);
            return Ok(res);
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class TarifaController : ControllerBase
    {
        private readonly ITarifaService _service;

        public TarifaController(ITarifaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<Respuesta<List<TarifaDto>>>> ObtenerTodos()
        {
            return Ok(await _service.ObtenerTodosAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Respuesta<TarifaDto>>> ObtenerPorId(int id)
        {
            var res = await _service.ObtenerPorIdAsync(id);
            if (!res.Exito) return NotFound(res);
            return Ok(res);
        }

        [HttpPost]
        public async Task<ActionResult<Respuesta<TarifaDto>>> Crear([FromBody] TarifaDto dto)
        {
            var res = await _service.CrearAsync(dto);
            if (!res.Exito) return BadRequest(res);
            return Ok(res);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<Respuesta<bool>>> Actualizar(int id, [FromBody] TarifaDto dto)
        {
            var res = await _service.ActualizarAsync(id, dto);
            if (!res.Exito) return BadRequest(res);
            return Ok(res);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Respuesta<bool>>> Eliminar(int id)
        {
            var res = await _service.EliminarAsync(id);
            if (!res.Exito) return BadRequest(res);
            return Ok(res);
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class VehiculoController : ControllerBase
    {
        private readonly IVehiculoService _service;

        public VehiculoController(IVehiculoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<Respuesta<List<VehiculoDto>>>> ObtenerTodos()
        {
            return Ok(await _service.ObtenerTodosAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Respuesta<VehiculoDto>>> ObtenerPorId(int id)
        {
            var res = await _service.ObtenerPorIdAsync(id);
            if (!res.Exito) return NotFound(res);
            return Ok(res);
        }

        [HttpPost]
        public async Task<ActionResult<Respuesta<VehiculoDto>>> Crear([FromBody] VehiculoDto dto)
        {
            var res = await _service.CrearAsync(dto);
            if (!res.Exito) return BadRequest(res);
            return Ok(res);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<Respuesta<bool>>> Actualizar(int id, [FromBody] VehiculoDto dto)
        {
            var res = await _service.ActualizarAsync(id, dto);
            if (!res.Exito) return BadRequest(res);
            return Ok(res);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<Respuesta<bool>>> Eliminar(int id)
        {
            var res = await _service.EliminarAsync(id);
            if (!res.Exito) return BadRequest(res);
            return Ok(res);
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class IngresoVehiculoController : ControllerBase
    {
        private readonly IIngresoVehiculoService _service;

        public IngresoVehiculoController(IIngresoVehiculoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<Respuesta<List<IngresoVehiculoDto>>>> ObtenerTodos()
        {
            return Ok(await _service.ObtenerTodosAsync());
        }

        [HttpGet("activos")]
        public async Task<ActionResult<Respuesta<List<IngresoVehiculoDto>>>> ObtenerActivos()
        {
            return Ok(await _service.ObtenerActivosAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Respuesta<IngresoVehiculoDto>>> ObtenerPorId(int id)
        {
            var res = await _service.ObtenerPorIdAsync(id);
            if (!res.Exito) return NotFound(res);
            return Ok(res);
        }

        [HttpPost("ingreso")]
        public async Task<ActionResult<Respuesta<IngresoVehiculoDto>>> RegistrarIngreso([FromBody] RegistrarIngresoDto dto)
        {
            var res = await _service.RegistrarIngresoAsync(dto);
            if (!res.Exito) return BadRequest(res);
            return Ok(res);
        }

        [HttpPost("salida")]
        public async Task<ActionResult<Respuesta<FacturaDto>>> RegistrarSalida([FromBody] RegistrarSalidaDto dto)
        {
            var res = await _service.RegistrarSalidaAsync(dto);
            if (!res.Exito) return BadRequest(res);
            return Ok(res);
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class FacturaController : ControllerBase
    {
        private readonly IFacturaService _service;

        public FacturaController(IFacturaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<Respuesta<List<FacturaDto>>>> ObtenerTodos()
        {
            return Ok(await _service.ObtenerTodosAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Respuesta<FacturaDto>>> ObtenerPorId(int id)
        {
            var res = await _service.ObtenerPorIdAsync(id);
            if (!res.Exito) return NotFound(res);
            return Ok(res);
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _service;

        public DashboardController(IDashboardService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<Respuesta<DashboardDto>>> ObtenerResumen()
        {
            return Ok(await _service.ObtenerResumenAsync());
        }
    }
}
