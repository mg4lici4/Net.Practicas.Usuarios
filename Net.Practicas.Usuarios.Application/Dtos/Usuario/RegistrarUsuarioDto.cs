namespace Net.Practicas.Usuarios.Application.Dtos.Usuario
{
    public class RegistrarUsuarioDto
    {
        public long IdPersona { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Contrasenia { get; set; } = string.Empty;
        public int Rol { get; set; }
    }
}
