using BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ENTITY;

namespace Taller1
{
    public class Principal
    {
        ReservaService servicio;
        public Principal()
        {
            servicio = new ReservaService();
        }
        public void MenuPrincipal()
        {
            int opcion;

            do
            {
                Console.Clear();
                Console.SetCursorPosition(20, 9); Console.Write("1. Gestion Reservas ...");
                Console.SetCursorPosition(20, 12); Console.Write("0. Salir");
                Console.SetCursorPosition(20, 6); Console.Write("M E N U   P R I N C I P A L");

                Console.SetCursorPosition(20, 15); Console.Write("Seleccione una opción: ");

                Console.SetCursorPosition(44, 15); opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        new VistaReserva().MenuReserva();
                        break;

                    default:
                        break;
                }

            } while (opcion != 0);
        }



    }
}
