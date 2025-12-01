
namespace Guia_13_Parcial_2.Models
{
    public class Vehiculo
    {
        private string patente { get; set; }
        private double kilometraje { get; set; }

   
        public void crearvehiculo(string patente, double km)
        {
            this.patente = patente;
            this.kilometraje = km;
        }
        public void CargarViaje(double kmetros)
        {
            this.kilometraje += kmetros;
        }
        public double VerKilometros()
        {
            return kilometraje;
        }
        public string VerPatente()
        {
            return $@"{patente}";
        }
    }
}
