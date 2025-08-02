namespace Academia.Persona
{
    public class Persona
    {
        private static int ultimoIdPersona = 0;
        private int IdPersona { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Direccion {  get; set; }
        public int LegajoPersona { get; set; }
        private string Password { get; set; }
        public string FechaNacimiento { get; set; }
        public int Telefono { get; set; }
        public string Email { get; set; }

        // Método público para devolver el Id privado
        public int DevolverIdPersona()
        {

            return IdPersona;
        }
        public Persona(string nombre, string apellido, string direccion, int legajoPersona, string password, string fechaNacimiento, int telefono, string email)
        {
            this.IdPersona = aumentarIdPersona();
            this.Nombre = nombre;
            this.Apellido = apellido;
            this.Direccion = direccion;
            this.LegajoPersona = legajoPersona;
            this.Password = password;
            this.FechaNacimiento = fechaNacimiento;
            this.Telefono = telefono;
            this.Email = email;
           
        }
        public static int aumentarIdPersona()
        {
            ultimoIdPersona++;
            return ultimoIdPersona;
        }
    }
}
