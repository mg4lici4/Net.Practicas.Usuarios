namespace Net.Practicas.Usuarios.Application.Dtos.Usuario
{
    public class UsuarioDto
    {
        public long IdPersona { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int Rol { get; set; }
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
