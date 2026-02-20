using System.Net.Http.Json;
using IZUMU.Clientes.Web.Models;

namespace IZUMU.Clientes.Web.Services
{
    public class ClienteService
    {
        private readonly HttpClient _http;

        public ClienteService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Cliente>> ObtenerClientes()
        {
            return await _http.GetFromJsonAsync<List<Cliente>>("http://localhost:5282/api/clientes");
        }
    }
}