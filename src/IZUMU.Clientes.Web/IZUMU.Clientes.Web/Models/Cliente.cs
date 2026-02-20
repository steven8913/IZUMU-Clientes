using System.ComponentModel.DataAnnotations;
namespace IZUMU.Clientes.Web.Models

{
    public class Cliente
    {
        public int Id { get; set; }
        public int TipoIdentificacionId { get; set; }
        public string? NumeroIdentificacion { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string? PrimerNombre { get; set; }
        public string? SegundoNombre { get; set; }
        public string? PrimerApellido { get; set; }
        public string? SegundoApellido { get; set; }
        public string? Direccion { get; set; }
        public string? Celular { get; set; }
        [Required]
        [EmailAddress(ErrorMessage = "El email no tiene formato válido")]
        public string? Email { get; set; }
        public int PlanId { get; set; }
    }
}