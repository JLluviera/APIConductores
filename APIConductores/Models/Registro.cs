using System.ComponentModel.DataAnnotations;

namespace APIConductores.Models
{
    public class Registro
    {
        
        public int Id { get; set; }
        [Required]
        public string Matricula { get; set; }

        public int Puntos { get; set; }
    }
}
