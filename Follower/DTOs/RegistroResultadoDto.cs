namespace Follower.DTOs
{
    public class RegistroResultadoDto
    {
        public bool Exitoso { get; set; }
        public bool CorreoRegistrado { get; set; }
        public string? MensajeError { get; set; }
    }
}
