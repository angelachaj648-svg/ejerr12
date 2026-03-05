int numero;
int suma = 0;
do
{
	Console.WriteLine("Ingrse un numero (0 para salir )");
	numero = int.Parse(Console.ReadLine());
	suma += numero;
}while(numero != 0);
Console.WriteLine("SUMA total es " + suma);

