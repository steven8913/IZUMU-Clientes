using Microsoft.AspNetCore.Mvc;
using IZUMU.Clientes.Web.Services;
using IZUMU.Clientes.Web.Models;

namespace IZUMU.Clientes.Web.Controllers
{
    public class ClientesController : Controller
    {
        private readonly ClienteService _service;

        public ClientesController(ClienteService service)
        {
            _service = service;
        }

        // ================= LISTAR =================
        public async Task<IActionResult> Index()
        {
            var clientes = await _service.ObtenerClientes();
            return View(clientes);
        }

        // ================= CREATE GET =================
        public IActionResult Create()
        {
            return View();
        }

        // ================= CREATE POST =================
        [HttpPost]
        public async Task<IActionResult> Create(Cliente cliente)
        {
            using var http = new HttpClient();

            var response = await http.PostAsJsonAsync(
                "http://localhost:5282/api/clientes",
                cliente);

            if (response.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = "Cliente creado correctamente ✅";
                return RedirectToAction("Index");
            }

            var error = await response.Content.ReadAsStringAsync();
            ViewBag.Error = error;
            return View(cliente);
        }

        // ================= EDIT GET =================
        public async Task<IActionResult> Edit(int id)
        {
            var clientes = await _service.ObtenerClientes();
            var cliente = clientes.FirstOrDefault(x => x.Id == id);

            if (cliente == null)
                return NotFound();

            return View(cliente);
        }

        // ================= EDIT POST =================
        [HttpPost]
        public async Task<IActionResult> Edit(Cliente cliente)
        {
            using var http = new HttpClient();

            var response = await http.PutAsJsonAsync(
                $"http://localhost:5282/api/clientes/{cliente.Id}",
                cliente);

            if (response.IsSuccessStatusCode)
            {
                TempData["Mensaje"] = "Cliente actualizado correctamente ✏️";
                return RedirectToAction("Index");
            }

            var error = await response.Content.ReadAsStringAsync();
            ViewBag.Error = error;
            return View(cliente);
        }

        // ================= DELETE =================
        public async Task<IActionResult> Delete(int id)
        {
            using var http = new HttpClient();

            var response = await http.DeleteAsync(
                $"http://localhost:5282/api/clientes/{id}");

            if (response.IsSuccessStatusCode)
                TempData["Mensaje"] = "Cliente eliminado correctamente 🗑️";
            else
                TempData["Error"] = "No se pudo eliminar el cliente";

            return RedirectToAction("Index");
        }
    }
}