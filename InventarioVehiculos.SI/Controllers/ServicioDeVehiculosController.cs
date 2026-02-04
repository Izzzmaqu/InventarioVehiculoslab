using InventarioVehiculos.BL;
using InventarioVehiculos.Model;
using Microsoft.AspNetCore.Mvc;

namespace InventarioVehiculos.SI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicioDeVehiculosController : ControllerBase
    {
        private readonly IAdministradorDeVehiculos _admin;

        public ServicioDeVehiculosController(IAdministradorDeVehiculos admin)
        {
            _admin = admin;
        }

        [HttpGet("ObtenerTodos")]
        public async Task<ActionResult<IEnumerable<Vehiculo>>> ObtenerTodos()
        {
            var lista = await _admin.ObtenerListaAsync();
            return Ok(lista);
        }

        [HttpGet("ObtenerPorId")]
        public async Task<ActionResult<Vehiculo>> ObtenerPorId(int id)
        {
            var vehiculo = await _admin.ObtenerVehiculoAsync(id);
            if (vehiculo == null)
                return NotFound();
            return Ok(vehiculo);
        }

        [HttpPost("Agregar")]
        public async Task<ActionResult> Agregar([FromBody] Vehiculo vehiculo)
        {
            try
            {
                await _admin.AgregarAsync(vehiculo);
                return CreatedAtAction(nameof(ObtenerPorId), new { id = vehiculo.Id }, vehiculo);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("Actualizar")]
        public async Task<IActionResult> Actualizar([FromBody] Vehiculo vehiculo)
        {
            try
            {
                await _admin.ActualizarAsync(vehiculo);
                return Ok(vehiculo);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("Eliminar")]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                await _admin.EliminarAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
    }
}
