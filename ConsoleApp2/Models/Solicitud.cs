namespace SistemaVacaciones
{
    // Clase simple para los datos que pide el empleado
    public class Solicitud
    {
        public string Empleado { get; set; }
        public int Dias { get; set; }

        public Solicitud(string nombre, int cantidad)
        {
            Empleado = nombre;
            Dias = cantidad;
        }
    }
}