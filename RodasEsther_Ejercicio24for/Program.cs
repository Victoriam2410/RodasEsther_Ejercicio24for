Console.Write("cuantos notas ingresará?: ");
int notas = int.Parse(Console.ReadLine());
double x = 0;
for (int i = 1; i <= notas; i++)
{
    Console.WriteLine("Ingrese la nota: ");
    double numero = double.Parse(Console.ReadLine());
    x = x + numero;
}
double promedio = x / notas;
if (promedio>= 61)
{
    Console.WriteLine("aprobado");
}
else
{
    Console.WriteLine("reprobado");
}