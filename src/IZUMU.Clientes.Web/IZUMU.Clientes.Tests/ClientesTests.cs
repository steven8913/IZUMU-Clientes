using Xunit;
using Microsoft.EntityFrameworkCore;
using IZUMU.Clientes.Api.Controllers;
using IZUMU.Clientes.Api.Data;
using IZUMU.Clientes.Api.Models;  // Asegurarnos de usar la clase Cliente de la API
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace IZUMU.Clientes.Tests
{
    public class ClientesTests
    {
        private AppDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // Usamos una base en memoria única para cada prueba
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task CrearCliente_Valido_DebeGuardar()
        {
            var context = GetDbContext();
            var controller = new ClientesController(context);

            var cliente = new IZUMU.Clientes.Api.Models.Cliente
            {
                TipoIdentificacionId = 1,
                NumeroIdentificacion = "123",
                PrimerNombre = "Juan",
                SegundoNombre = "Carlos",
                PrimerApellido = "Perez",
                SegundoApellido = "Lopez",
                Direccion = "Calle 1",
                Celular = "3001234567",
                Email = "test@test.com",
                PlanId = 1
            };

            var resultado = await controller.CrearCliente(cliente);

            Assert.IsType<OkObjectResult>(resultado); // Esperamos que devuelva un "Ok"
        }

        [Fact]
        public async Task CrearCliente_Duplicado_DebeRetornarError()
        {
            var context = GetDbContext();
            var controller = new ClientesController(context);

            var clienteBase = new Cliente
            {
                TipoIdentificacionId = 1,
                NumeroIdentificacion = "999",
                PrimerNombre = "Juan",
                SegundoNombre = "Carlos",
                PrimerApellido = "Perez",
                SegundoApellido = "Lopez",
                Direccion = "Calle 1",
                Celular = "3000000000",
                Email = "juan@test.com",
                FechaNacimiento = DateTime.Now,
                PlanId = 1
            };

            await controller.CrearCliente(clienteBase);

            var clienteDuplicado = new Cliente
            {
                TipoIdentificacionId = 1,
                NumeroIdentificacion = "999",
                PrimerNombre = "Pedro",
                SegundoNombre = "Luis",
                PrimerApellido = "Ramirez",
                SegundoApellido = "Gomez",
                Direccion = "Calle 2",
                Celular = "3111111111",
                Email = "pedro@test.com",
                FechaNacimiento = DateTime.Now,
                PlanId = 2
            };

            var resultado = await controller.CrearCliente(clienteDuplicado);

            Assert.IsType<BadRequestObjectResult>(resultado);
        }

        [Fact]
        public async Task ActualizarCliente_NoExiste_DebeRetornar404()
        {
            var context = GetDbContext();
            var controller = new ClientesController(context);

            // Intentamos actualizar un cliente que no existe
            var cliente = new IZUMU.Clientes.Api.Models.Cliente { Id = 99 }; // Un ID que no existe

            var resultado = await controller.ActualizarCliente(99, cliente);

            Assert.IsType<NotFoundObjectResult>(resultado); // Esperamos un "NotFound"
        }

        [Fact]
        public async Task EliminarCliente_NoExiste_DebeRetornar404()
        {
            var context = GetDbContext();
            var controller = new ClientesController(context);

            // Intentamos eliminar un cliente que no existe
            var resultado = await controller.EliminarCliente(99); // Un ID que no existe

            Assert.IsType<NotFoundObjectResult>(resultado); // Esperamos un "NotFound"
        }
    }
}