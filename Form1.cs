using Guia_13_Parcial_2.Models;
using static System.Net.Mime.MediaTypeNames;

namespace Guia_13_Parcial_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Servicio service = new Servicio();
     
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            FDatos vtnDatos = new FDatos();
            if (vtnDatos.ShowDialog() == DialogResult.OK)
            {
                string patente = vtnDatos.tbPatente.Text;
                double km = Convert.ToDouble(vtnDatos.tbKm.Text);

                service.CrearVehiculo(patente, km);
                MessageBox.Show("Se creo el Vehiculo");
            }
            vtnDatos.tbKm.Clear();
            vtnDatos.tbPatente.Clear();
            Actualizar();
            vtnDatos.Dispose();

        }

        private void btnCargarViaje_Click_1(object sender, EventArgs e)
        {
            FDatos vtnDatos = new FDatos();

            if (vtnDatos.ShowDialog() == DialogResult.OK)
            {
                string p = vtnDatos.tbPatente.Text;
                double km = Convert.ToDouble(vtnDatos.tbKm.Text);

                service.CargarViaje(p, km);
                lbViajes.Text = service.CantViajes().ToString();
            }
        }

        private void btnResumen_Click(object sender, EventArgs e)
        {
            FResumen vtnResumen = new FResumen();
            vtnResumen.lbResumen.Items.Clear();
            service.OrdenarVehiculos();
            for (int i = 0; i < service.CantAutos(); i++)
            {
                string txt = $"Patente: {service.vehiculos[i].VerPatente()} - KM: {service.vehiculos[i].VerKilometros()}";
                vtnResumen.lbResumen.Items.Add(txt);
            }

            vtnResumen.lbResumen.Items.Add($"Cantidad de Viajes: {service.CantViajes()}");
            double promedioKM = (double)service.KilometrosRegistrados() / service.CantAutos();
            vtnResumen.lbResumen.Items.Add($"Promedio kilometros tota:{promedioKM}");
            vtnResumen.ShowDialog();
        }

        private void Actualizar()
        {
            listBoxPatentes.Items.Clear();
            for (int i = 0; i < service.CantAutos(); i++)
            {
                listBoxPatentes.Items.Add($"Patente: {service.vehiculos[i].VerPatente()}");
            }
        }
    }
}
