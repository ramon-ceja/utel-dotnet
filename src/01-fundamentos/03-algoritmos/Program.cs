// Ejercicio encontrar con estructura de control X numero, es mayor o no


double numero;
string respuesta = "";
bool decision = true;
double numeroComparar;

Console.WriteLine("Este programa tiene la finalidad de determinar si el número proporcionado es mayor o no\n");
Console.WriteLine("Ingrese un número: ");


while(!double.TryParse(Console.ReadLine(), out numero))
{
    Console.WriteLine("Número inválido\n");
    Console.WriteLine("Ingrese un número: ");
}

Console.WriteLine("Numero ingresado correctamente\n");

do {
    // instrucciones a repetir mientras la decisión sea verdadera

    Console.Clear();
    Console.WriteLine($"El numero recopilado es: {numero}");
    Console.WriteLine("-----------------------");
    Console.WriteLine("Ingresa un numero a comparar:");

    while(!double.TryParse(Console.ReadLine(), out numeroComparar)){
        Console.WriteLine("Número inválido\n");
        Console.WriteLine("Ingresa un numero a comparar: ");
    }
    Console.WriteLine("-----------------------");

    if(numeroComparar == numero)
    {
        Console.WriteLine("El número a comparar es igual al número base\n");
    } else if(numeroComparar > numero)
    {
        Console.WriteLine("El número a comparar es mayor que el número base\n");
    } else
    {
        Console.WriteLine("El numero a comparar es menor que el número base\n");
    }
    Console.WriteLine("¿Deseas comparar otro número? (S/N) o (Y/N): ");
    respuesta = Console.ReadLine();

    while(respuesta.ToLower() != "s" && respuesta.ToLower() != "n" && respuesta.ToLower() != "y")
    {
        Console.WriteLine("Respuesta inválida. Por favor ingresa S/N: ");
        respuesta = Console.ReadLine();
    }
    if(respuesta.ToLower() != "s" && respuesta.ToLower() != "y")
    {
        decision = false;
    }
    
} while (decision == true);
Console.WriteLine("-----------------------");
Console.WriteLine("Programa finalizado");


