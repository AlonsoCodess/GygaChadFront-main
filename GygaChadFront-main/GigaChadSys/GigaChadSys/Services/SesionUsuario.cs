namespace GigaChadSys.Services;

public class SesionUsuario
{
    public int? IdUsuario { get; set; }
    public string Nombre { get; set; } = "";
    public string Email { get; set; } = "";
    public string Rol { get; set; } = "";

    public bool EstaLogueado => IdUsuario.HasValue;

    public void CerrarSesion()
    {
        IdUsuario = null;
        Nombre = "";
        Email = "";
        Rol = "";
    }
}