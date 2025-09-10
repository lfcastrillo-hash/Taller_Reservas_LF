using ENTITY;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DAL
{
    public class ReservaRepository : IReservaRepository<Reserva>
    {
        string ruta = "Reservas.txt";
      

        public string Agregar(Reserva reserva)
        {
            try
            {
                //1
                StreamWriter sw = new StreamWriter(ruta, true);
                //2
                sw.WriteLine($"{reserva.Id};{reserva.Solicitante};{reserva.Sala};{reserva.Fecha}");
                // cerrar
                sw.Close();
                return $" Se guardó el solicitante {reserva.Solicitante}";
            }
            catch (Exception ex)
            {
                return "Error al guardar ..." + "\n" + ex.Message;
            }
        }

     
        public List<Reserva> ObtenerTodas()
        {
            List<Reserva> listaRazas = new List<Reserva>();
            try
            {
                StreamReader lector = new StreamReader(ruta);
                while (!lector.EndOfStream)
                {
                    var linea = lector.ReadLine();
                    listaRazas.Add(MapearReserva(linea));
                }
                lector.Close();
                return listaRazas;
            }
            catch (Exception)
            {
                return null;
            }
        }


        private Reserva MapearReserva(string linea)
        {
            

            Reserva reserva = new Reserva();

            var aux = linea.Split(';');

            reserva.Id = int.Parse(aux[0]);

            reserva.Solicitante = aux[1];

            reserva.Sala = aux[2];

            reserva.Fecha = aux[3];


            return reserva;
            
        }
    }
}

