using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IZUMU.Clientes.Api.Data;
using IZUMU.Clientes.Api.Models;

namespace IZUMU.Clientes.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ClientesController(AppDbContext context)
        {
            _context = context;
        }

        // ================= GET =================
        [HttpGet]
        public async Task<IActionResult> GetClientes()
        {
            var clientes = await _context.Clientes.ToListAsync();
            return Ok(clientes);
        }

        // ================= POST =================
        [HttpPost]
        public async Task<IActionResult> CrearCliente(Cliente cliente)
        {
            var existe = await _context.Clientes
                .AnyAsync(c => c.TipoIdentificacionId == cliente.TipoIdentificacionId
                            && c.NumeroIdentificacion == cliente.NumeroIdentificacion);

            if (existe)
                return BadRequest("El cliente ya está registrado.");

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            return Ok(cliente);
        }

        // ================= PUT =================
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarCliente(int id, Cliente cliente)
        {
            if (id != cliente.Id)
                return BadRequest("El id no coincide.");

            var clienteDb = await _context.Clientes.FindAsync(id);

            if (clienteDb == null)
                return NotFound("Cliente no encontrado.");

            // 🔥 VALIDACIÓN CORRECTA DE DUPLICADOS
            var existe = await _context.Clientes
                .AnyAsync(c => c.TipoIdentificacionId == cliente.TipoIdentificacionId
                            && c.NumeroIdentificacion == cliente.NumeroIdentificacion
                            && c.Id != id); // ← ESTA LÍNEA ES LA SOLUCIÓN

            if (existe)
                return BadRequest("Ya existe otro cliente con ese documento.");

            clienteDb.TipoIdentificacionId = cliente.TipoIdentificacionId;
            clienteDb.NumeroIdentificacion = cliente.NumeroIdentificacion;
            clienteDb.FechaNacimiento = cliente.FechaNacimiento;
            clienteDb.PrimerNombre = cliente.PrimerNombre;
            clienteDb.SegundoNombre = cliente.SegundoNombre;
            clienteDb.PrimerApellido = cliente.PrimerApellido;
            clienteDb.SegundoApellido = cliente.SegundoApellido;
            clienteDb.Direccion = cliente.Direccion;
            clienteDb.Celular = cliente.Celular;
            clienteDb.Email = cliente.Email;
            clienteDb.PlanId = cliente.PlanId;

            await _context.SaveChangesAsync();

            return Ok(clienteDb);
        }

        // ================= DELETE =================
        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarCliente(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente == null)
                return NotFound("Cliente no encontrado.");

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();

            return Ok("Cliente eliminado correctamente.");
        }
    }
}