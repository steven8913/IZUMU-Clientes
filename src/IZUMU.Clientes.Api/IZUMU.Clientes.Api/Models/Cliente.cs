using System.ComponentModel.DataAnnotations.Schema;
namespace IZUMU.Clientes.Api.Models

{
    [Table("Cliente")]
    public class Cliente
    {
        public int Id { get; set; }
        public int TipoIdentificacionId { get; set; }
        public string NumeroIdentificacion { get; set; }
        public DateTime FechaNacimiento { get; set; }

        public string PrimerNombre { get; set; }
        public string SegundoNombre { get; set; }
        public string PrimerApellido { get; set; }
        public string SegundoApellido { get; set; }

        public string Direccion { get; set; }
        public string Celular { get; set; }
        public string Email { get; set; }

        public int PlanId { get; set; }
    }
}