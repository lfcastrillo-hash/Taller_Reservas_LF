using DAL;
using ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BLL
{
    public class ReservaService : IReservaRepository<Reserva>
    {

        List<Reserva> reservas;
        ReservaRepository reservasRepository;
        public ReservaService()
        {
            reservasRepository = new ReservaRepository();
            reservas = reservasRepository.ObtenerTodas();
        }


        public string Agregar(Reserva reserva)
        {
           
            var mensaje = reservasRepository.Agregar(reserva);
            reservas = reservasRepository.ObtenerTodas();
            return mensaje;
        }

        
        public List<Reserva> ObtenerTodas()
        {
            return reservas;
        }

    }
}

