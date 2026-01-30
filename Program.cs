using System.Linq.Expressions;

Console.WriteLine("Hello, World!");/*
Escribe un programa en C# que realice lo siguiente:
1. Solicite al usuario que ingrese su nombre.
2. Solicite al usuario que ingrese su edad.
3. Verifique si el usuario es mayor de edad (18 años o más) y muestre un mensaje adecuado.
4. Utilice un bucle for para imprimir los números del 1 al 10.*/

Console.WriteLine("dame tu nombre");
string nombre = Console.ReadLine()!;

bool NumeroValido = false;

Console.WriteLine("dame tu edad");
do 
{
if (int.TryParse(Console.ReadLine(), out int edad))
{
    if (edad >= 18)
   {
    Console.WriteLine($" {nombre}, Eres mayor de edad");
    NumeroValido = true;
    break;
    }
else
   {
    Console.WriteLine($"{nombre}, Eres menor de edad");
    NumeroValido = true;
    break;
   }
}
else
{
    Console.WriteLine("inserta un numerooo");
}
} while (NumeroValido == false);

for (int i=1;i<11;i++)
{
    Console.WriteLine($"Numero = {i}");
}


