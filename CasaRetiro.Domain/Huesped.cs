namespace CasaRetiro.Domain
{
    public class Huesped : Persona
    {
        public string Telefono { get; set; }

       
#pragma warning disable CS8618 // Un campo que no acepta valores NULL debe contener un valor distinto de NULL al salir del constructor. Considere la posibilidad de agregar el modificador "required" o declararlo como un valor que acepta valores NULL.
        public Huesped() : base()
#pragma warning restore CS8618 // Un campo que no acepta valores NULL debe contener un valor distinto de NULL al salir del constructor. Considere la posibilidad de agregar el modificador "required" o declararlo como un valor que acepta valores NULL.
        {
        }

        
        public Huesped(string nombre, string telefono) : base(nombre)
        {
            Telefono = telefono;
        }

        public override string ObtenerInfo()
        {
            return $"Huésped: {Nombre} - Tel: {Telefono}";
        }
    }
}