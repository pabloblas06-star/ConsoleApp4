// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
{
    static void Main(string[] args)
    {
        Console.Write("Ingrese el primer número: ");
        int numero1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Ingrese el segundo número: ");
        int numero2 = Convert.ToInt32(Console.ReadLine());

        // Suma
        int suma = numero1 + numero2;
        Console.WriteLine("Resultado de la suma: " + suma);

        // Multiplicación
        int multiplicacion = numero1 * numero2;
        Console.WriteLine("Resultado de la multiplicación: " + multiplicacion);
    }
}