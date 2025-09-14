namespace EstructuraIfElse2025B
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double promedio;

            Console.WriteLine("Ingrese el promedio del estudiante:");

            promedio = Convert.ToDouble(Console.ReadLine());

            if (promedio >= 6)
            {
                Console.WriteLine("El estudiante ha aprobado.");
            }
            else if (promedio >= 5 && promedio < 6)
            {
                Console.WriteLine("El estudiante debe ir a extra.");
            }
            else
            {
                Console.WriteLine("El estudiante ha reprobado.");
            }

            Console.ReadKey();

            //Operador Ternario


            Console.WriteLine(operadorTernario(promedio));
        }

        //Metodo con operador ternario
        static string operadorTernario(double promedio)
        {
            string resultado = "El alumno ";

            return resultado += promedio >= 6 ? "aprobó" : "reprobó";

        }
    }
}
