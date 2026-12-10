using Microsoft.AspNetCore.Mvc;
using Salon_Backend.Logica.Dtos;
using Salon_Backend.Logica.Services;

namespace Salon_Backend.Controllers;

[ApiController]
[Route("api/categorias-servicio")]
public class CategoriasServicioController(ICategoriaServicioService service) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IReadOnlyList<CategoriaServicioDto>>> GetAll(CancellationToken ct) => Ok(await service.ObtenerTodosAsync(ct));
    [HttpGet("{id:int}")] public async Task<ActionResult<CategoriaServicioDto>> Get(int id, CancellationToken ct) => Ok(await service.ObtenerPorIdAsync(id, ct));
    [HttpPost] public async Task<ActionResult<CategoriaServicioDto>> Post(CategoriaServicioGuardarDto dto, CancellationToken ct) { var result = await service.CrearAsync(dto, ct); return CreatedAtAction(nameof(Get), new { id = result.Id }, result); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Put(int id, CategoriaServicioGuardarDto dto, CancellationToken ct) { await service.ActualizarAsync(id, dto, ct); return NoContent(); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id, CancellationToken ct) { await service.EliminarAsync(id, ct); return NoContent(); }
}

[ApiController]
[Route("api/clientes")]
public class ClientesController(IClienteService service) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IReadOnlyList<ClienteDto>>> GetAll([FromQuery] string? busqueda, CancellationToken ct) => Ok(await service.ObtenerTodosAsync(busqueda, ct));
    [HttpGet("{id:int}")] public async Task<ActionResult<ClienteDto>> Get(int id, CancellationToken ct) => Ok(await service.ObtenerPorIdAsync(id, ct));
    [HttpPost] public async Task<ActionResult<ClienteDto>> Post(ClienteGuardarDto dto, CancellationToken ct) { var result = await service.CrearAsync(dto, ct); return CreatedAtAction(nameof(Get), new { id = result.Id }, result); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Put(int id, ClienteGuardarDto dto, CancellationToken ct) { await service.ActualizarAsync(id, dto, ct); return NoContent(); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id, CancellationToken ct) { await service.EliminarAsync(id, ct); return NoContent(); }
}

[ApiController]
[Route("api/servicios")]
public class ServiciosController(IServicioService service) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IReadOnlyList<ServicioDto>>> GetAll(CancellationToken ct) => Ok(await service.ObtenerTodosAsync(ct));
    [HttpGet("{id:int}")] public async Task<ActionResult<ServicioDto>> Get(int id, CancellationToken ct) => Ok(await service.ObtenerPorIdAsync(id, ct));
    [HttpPost] public async Task<ActionResult<ServicioDto>> Post(ServicioGuardarDto dto, CancellationToken ct) { var result = await service.CrearAsync(dto, ct); return CreatedAtAction(nameof(Get), new { id = result.Id }, result); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Put(int id, ServicioGuardarDto dto, CancellationToken ct) { await service.ActualizarAsync(id, dto, ct); return NoContent(); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id, CancellationToken ct) { await service.EliminarAsync(id, ct); return NoContent(); }
}

[ApiController]
[Route("api/estilistas")]
public class EstilistasController(IEstilistaService service) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IReadOnlyList<EstilistaDto>>> GetAll(CancellationToken ct) => Ok(await service.ObtenerTodosAsync(ct));
    [HttpGet("{id:int}")] public async Task<ActionResult<EstilistaDto>> Get(int id, CancellationToken ct) => Ok(await service.ObtenerPorIdAsync(id, ct));
    [HttpPost] public async Task<ActionResult<EstilistaDto>> Post(EstilistaGuardarDto dto, CancellationToken ct) { var result = await service.CrearAsync(dto, ct); return CreatedAtAction(nameof(Get), new { id = result.Id }, result); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Put(int id, EstilistaGuardarDto dto, CancellationToken ct) { await service.ActualizarAsync(id, dto, ct); return NoContent(); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id, CancellationToken ct) { await service.EliminarAsync(id, ct); return NoContent(); }
}

[ApiController]
[Route("api/horarios")]
public class HorariosController(IHorarioService service) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IReadOnlyList<HorarioDto>>> GetAll(CancellationToken ct) => Ok(await service.ObtenerTodosAsync(ct));
    [HttpGet("{id:int}")] public async Task<ActionResult<HorarioDto>> Get(int id, CancellationToken ct) => Ok(await service.ObtenerPorIdAsync(id, ct));
    [HttpPost] public async Task<ActionResult<HorarioDto>> Post(HorarioGuardarDto dto, CancellationToken ct) { var result = await service.CrearAsync(dto, ct); return CreatedAtAction(nameof(Get), new { id = result.Id }, result); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Put(int id, HorarioGuardarDto dto, CancellationToken ct) { await service.ActualizarAsync(id, dto, ct); return NoContent(); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id, CancellationToken ct) { await service.EliminarAsync(id, ct); return NoContent(); }
}

[ApiController]
[Route("api/citas")]
public class CitasController(ICitaService service) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IReadOnlyList<CitaDto>>> GetAll([FromQuery] DateTime? fecha, [FromQuery] int? estilistaId, [FromQuery] string? estado, [FromQuery] int? clienteId, CancellationToken ct) => Ok(await service.ObtenerTodosAsync(fecha, estilistaId, estado, clienteId, ct));
    [HttpGet("{id:int}")] public async Task<ActionResult<CitaDto>> Get(int id, CancellationToken ct) => Ok(await service.ObtenerPorIdAsync(id, ct));
    [HttpPost] public async Task<ActionResult<CitaDto>> Post(CitaGuardarDto dto, CancellationToken ct) { var result = await service.CrearAsync(dto, ct); return CreatedAtAction(nameof(Get), new { id = result.Id }, result); }
    [HttpPut("{id:int}")] public async Task<IActionResult> Put(int id, CitaGuardarDto dto, CancellationToken ct) { await service.ActualizarAsync(id, dto, ct); return NoContent(); }
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id, CancellationToken ct) { await service.EliminarAsync(id, ct); return NoContent(); }
}

[ApiController]
[Route("api/pagos")]
public class PagosController(IPagoService service) : ControllerBase
{
    [HttpGet("{id:int}")] public async Task<ActionResult<PagoDto>> Get(int id, CancellationToken ct) => Ok(await service.ObtenerPorIdAsync(id, ct));
    [HttpPost] public async Task<ActionResult<PagoDto>> Post(PagoGuardarDto dto, CancellationToken ct) { var result = await service.RegistrarAsync(dto, ct); return CreatedAtAction(nameof(Get), new { id = result.Id }, result); }
}

[ApiController]
[Route("api/reportes")]
public class ReportesController(ICitaService service) : ControllerBase
{
    [HttpGet("citas-del-dia")]
    public async Task<ActionResult<ReporteCitasDiaDto>> CitasDelDia([FromQuery] DateTime fecha, CancellationToken ct) => Ok(await service.ObtenerReporteDelDiaAsync(fecha, ct));
}
