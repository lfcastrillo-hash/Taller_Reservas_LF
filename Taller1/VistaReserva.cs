using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL;
using ENTITY;

namespace Taller1
{
    public class VistaReserva
    {
        ReservaService servicio;
        public VistaReserva()
        {
            servicio = new ReservaService();
        }
        public void MenuReserva()
        {
            int opcion;

            do
            {
                Console.Clear();
                Console.SetCursorPosition(20, 4); Console.WriteLine("G E S T I O N  R E S E R V A S");
                Console.SetCursorPosition(20, 6); Console.WriteLine("1. Agregar reservas");
                Console.SetCursorPosition(20, 9); Console.WriteLine("2. Mostrar reservas");
                Console.SetCursorPosition(20, 12); Console.WriteLine("0. Salir");

                Console.SetCursorPosition(20, 15); Console.WriteLine("Seleccione una opción: ");
                Console.SetCursorPosition(44, 15); opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        CapturarReserva();
                        break;
                    case 2:
                        ConsultarTodos();
                        break;


                }

            } while (opcion != 0);
        }

        private void ConsultarTodos()
        {
            int salto = 0;
            Console.Clear();
            Console.SetCursorPosition(12, 3); Console.WriteLine("L I S T A D O  D E  R E S E R V A S ");
            Console.SetCursorPosition(15, 5); Console.Write("-------------------------------------------");
            Console.SetCursorPosition(15, 6); Console.WriteLine("ID");
            Console.SetCursorPosition(28, 6); Console.WriteLine("NOMBRE");
            Console.SetCursorPosition(40, 6); Console.WriteLine("SALA");
            Console.SetCursorPosition(53, 6); Console.WriteLine("FECHA");


            foreach (var item in servicio.ObtenerTodas())
            {
                Console.SetCursorPosition(15, 8 + salto); Console.Write(item.Id);
                Console.SetCursorPosition(28, 8 + salto); Console.Write(item.Solicitante);
                Console.SetCursorPosition(40, 8 + salto); Console.Write(item.Sala);
                Console.SetCursorPosition(53, 8 + salto); Console.Write(item.Fecha);
                Console.SetCursorPosition(15, 9 + salto); Console.Write("-------------------------------------------");
                salto+=2;
            }
            Console.ReadKey();
        }

        private void CapturarReserva()
        {
            Reserva reserva = new Reserva();
            Console.Clear();

            Console.SetCursorPosition(12, 3); Console.WriteLine("I N F O R M A C I O N  D E   R E S E R V A S ");
            Console.SetCursorPosition(12, 6); Console.Write("Identificacion: ");
            reserva.Id = int.Parse(Console.ReadLine());
            Console.SetCursorPosition(12, 8); Console.Write("Nombre Solicitante: ");
            reserva.Solicitante = (Console.ReadLine());
            Console.SetCursorPosition(12, 10); Console.Write("Sala:");
            reserva.Sala = Console.ReadLine();
            Console.SetCursorPosition(12, 12); Console.Write("Fecha:");
            reserva.Fecha = (Console.ReadLine());

            var mensaje = servicio.Agregar(reserva);
            Console.SetCursorPosition(12, 14);
            Console.WriteLine(mensaje);
            Console.ReadKey();
        }
      
        
    }
}

