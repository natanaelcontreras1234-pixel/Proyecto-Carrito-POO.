using System;

namespace POO
{
    public abstract class Vehiculo
    {
        private bool encendido;

        public string Marca { get; set; }
        public string Modelo { get; set; }

        public Vehiculo(string marca, string modelo)
        {
            Marca = marca;
            Modelo = modelo;
            encendido = false;
        }

        public void Encender()
        {
            encendido = true;
        }

        public void Apagar()
        {
            encendido = false;
        }

        public bool EstaEncendido()
        {
            return encendido;
        }

        public abstract void Mover(ConsoleKey tecla);
        public abstract void Dibujar();
    }

    public class Carrito : Vehiculo
    {
        private int x;
        private int y;
        private int velocidad;

        public Carrito(string marca, string modelo, int posicionX, int posicionY)
            : base(marca, modelo)
        {
            x = posicionX;
            y = posicionY;
            velocidad = 1;
        }

        public override void Mover(ConsoleKey tecla)
        {
            if (!EstaEncendido())
            {
                return;
            }

            if (tecla == ConsoleKey.W && y > 3)
            {
                y--;
            }
            else if (tecla == ConsoleKey.S && y < Console.WindowHeight - 5)
            {
                y++;
            }
            else if (tecla == ConsoleKey.A && x > 0)
            {
                x--;
            }
            else if (tecla == ConsoleKey.D && x < Console.WindowWidth - 15)
            {
                x++;
            }
        }

        public override void Dibujar()
        {
            Console.SetCursorPosition(x, y);
            Console.Write("   ______");

            Console.SetCursorPosition(x, y + 1);
            Console.Write(" _/[] [\\_");

            Console.SetCursorPosition(x, y + 2);
            Console.Write("|_  ____  _|");

            Console.SetCursorPosition(x, y + 3);
            Console.Write("  O      O");
        }

        public void MostrarInfo()
        {
            Console.SetCursorPosition(0, 0);
            Console.WriteLine($"Marca: {Marca} | Modelo: {Modelo}");
            Console.WriteLine($"Estado: {(EstaEncendido() ? "Encendido" : "Apagado")}");
            Console.WriteLine("Controles: E encender | Q apagar | W A S D mover | ESC salir");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.CursorVisible = false;

            Carrito carrito = new Carrito("Toyota", "CarroDuro", 10, 8);

            bool salir = false;

            while (!salir)
            {
                Console.Clear();

                carrito.MostrarInfo();
                carrito.Dibujar();

                ConsoleKey tecla = Console.ReadKey(true).Key;

                if (tecla == ConsoleKey.E)
                {
                    carrito.Encender();
                }
                else if (tecla == ConsoleKey.Q)
                {
                    carrito.Apagar();
                }
                else if (tecla == ConsoleKey.Escape)
                {
                    salir = true;
                }
                else
                {
                    carrito.Mover(tecla);
                }
            }

            Console.Clear();
            Console.WriteLine("Programa finalizado.");
        }
    }
}