namespace Net.Practicas.Usuarios.Application.Dtos
{
    public class ResponseModelDto
    {
        public object Datos { get; set; }
        public string Mensage { get; set; } = string.Empty;

        public ResponseModelDto()
        {
            Datos = null!;
            Mensage = "Operación correcta.";
        }
        public ResponseModelDto(object datos)
        {
            Datos = datos;
            Mensage = "Operación correcta.";
        }
        public ResponseModelDto(string mensaje)
        {
            Mensage = mensaje;
            Datos = null!;
        }
    }
}
