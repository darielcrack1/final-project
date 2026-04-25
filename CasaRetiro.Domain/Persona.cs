namespace CasaRetiro.Domain
{
    public class Persona
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        // Constructor vacío (necesario para ASP.NET)
#pragma warning disable CS8618 // Un campo que no acepta valores NULL debe contener un valor distinto de NULL al salir del constructor. Considere la posibilidad de agregar el modificador "required" o declararlo como un valor que acepta valores NULL.
        public Persona()
#pragma warning restore CS8618 // Un campo que no acepta valores NULL debe contener un valor distinto de NULL al salir del constructor. Considere la posibilidad de agregar el modificador "required" o declararlo como un valor que acepta valores NULL.
        {
        }

        // Constructor con parámetros
        public Persona(string nombre)
        {
            Nombre = nombre;
        }

        public virtual string ObtenerInfo()
        {
            return Nombre;
        }
    }
}