namespace LibreriaApp.Core
{
    public class Autor
    {
        public string Nombre { get; set; }
        public string PaisOrigen { get; set; }
        public int AnioNacimiento { get; set; }

        public Autor(string nombre, string paisOrigen, int anioNacimiento)
        {
            Nombre = nombre;
            PaisOrigen = paisOrigen;
            AnioNacimiento = anioNacimiento;
        }
    }
}