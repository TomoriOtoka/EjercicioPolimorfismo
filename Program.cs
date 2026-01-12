using System.Security.Cryptography.X509Certificates;

namespace task_engine_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
          List<Figura> figuras = new List<Figura>();

           Rectangulo rectangulo = new Rectangulo();

            rectangulo.Base = 2;
            rectangulo.Altura = 5;
            
           Circulo circulo = new Circulo();

            circulo.Radio = 20;

            figuras.Add(circulo);
            figuras.Add(rectangulo);

            foreach (Figura f in figuras)
            {
                Console.WriteLine(f.CalcularArea()); 
            }
        }

        abstract public class Figura
        {
            public abstract double CalcularArea();
            
        }

        public class Rectangulo : Figura
        {
            public double Base { get; set; }
            public double Altura { get; set; }

            public override double CalcularArea()
            {
               double area = Base * Altura;
                return area;
            }
        }

        public class Circulo : Figura
        {
            public double Radio { get; set; }

            public override double CalcularArea()
            {
                double area = Math.PI * Math.Pow(Radio, 2);
                return area;
            }
        }
    }
}
