using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Net.Practicas.Usuarios.Domain.Entities
{
    [Table("Usuario")]
    [Index(nameof(Nombre), IsUnique = true)]
    public class UsuarioEntity
    {
        [Key]
        public long Id { get; set; }
        public long IdPersona { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Contrasenia { get; set; } = string.Empty;
        public int Rol {  get; set; }
        public int IntentosFallidos { get; set; }
        public bool Bloqueo { get; set; }
        public bool Activo { get; set; }
        public DateTime? FechaUltimoIntento { get; set; }
        public DateTime? FechaBloqueo { get; set; }
        public DateTime? FechaActivacion { get; set; }
        public DateTime? FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }
}
