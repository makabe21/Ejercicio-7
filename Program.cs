/*

using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Ingrese el primer número: ");
            double numero1 = double.Parse(Console.ReadLine());

            Console.Write("Ingrese el segundo número: ");
            double numero2 = double.Parse(Console.ReadLine());

            if (numero2 == 0)
            {
                throw new DivideByZeroException("No se puede dividir entre cero.");
            }

            double resultado = numero1 / numero2;
            Console.WriteLine($"Resultado de la división: {resultado}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Debe ingresar solo números.");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ocurrió un error inesperado: " + ex.Message);
        }
    }
}
*/

using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Ingrese el precio del producto: ");
            string entrada = Console.ReadLine();

            double precio = double.Parse(entrada);

            if (precio <= 0)
            {
                throw new Exception("El precio debe ser un número positivo.");
            }

            Console.WriteLine($"Precio registrado correctamente: Q{precio}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: El precio debe ser un número válido.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
