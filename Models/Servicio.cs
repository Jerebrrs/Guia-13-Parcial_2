using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Guia_13_Parcial_2.Models
{
    public class Servicio
    {

        private int cantAutos = 0;
        private int viajes = 0;
        public Vehiculo[] vehiculos = new Vehiculo[15];
        int n = 0;

        public void OrdenarVehiculos()
        {
            for (int i = 0; i < cantAutos; i++)
            {
                for (int j = i + 1; j < cantAutos; j++)
                {
                    if (vehiculos[i].VerKilometros() < vehiculos[j].VerKilometros())
                    {
                        Vehiculo aux = vehiculos[i];
                        vehiculos[i] = vehiculos[j];
                        vehiculos[j] = aux;
                    }
                }

            }
        }

        public double KilometrosRegistrados()
        {
            double kilometros = 0;
            for (int i = 0; i < cantAutos; i++)
            {
                kilometros += vehiculos[i].VerKilometros();
            }
            return kilometros;
        }

     
        public void CargarViaje(string p, double k)
        {
            int idx = Buscar(p);
            if (idx > -1)
            {
                vehiculos[idx].CargarViaje(k);
                viajes++;
            }
        }

        private int Buscar(string p)
        {
            int idx = -1;
            int cont = 0;
            while (idx == -1 && n < cantAutos)
            {
                if (vehiculos[cont].VerPatente() == p)
                {
                    idx = cont;

                }
                cont++;
            }
            return idx;
        }
        public Vehiculo VerVehiculo(int idx)
        {
            Vehiculo ve = null;

            if (idx >= 0 && idx < cantAutos)
            {
                ve = vehiculos[idx];
            }
            return ve;
        }


        public void CrearVehiculo(string p, double k)
        {
            Vehiculo v;
            if (cantAutos < 15)
            {
                v = new Vehiculo();
                v.crearvehiculo(p, k);
                vehiculos[cantAutos] = v;
                cantAutos++;
            }
        }
        public int CantViajes()
        {
            return viajes;
        }
        public int CantAutos()
        {
            return cantAutos;
        }

     
    }
}
