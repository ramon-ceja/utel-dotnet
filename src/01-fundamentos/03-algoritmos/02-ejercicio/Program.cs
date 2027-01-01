// Ejercicio entregar calificacion con letra
// 90-100 A
// 80-89 B
// 70-79 ¡C
// 60-69 D
// menos 60 F

double nota;
bool decision = true;

do{
    Console.Clear();
    Console.WriteLine("Este programa tiene la finalidad de dar califaciones");
    Console.WriteLine("-----------------------");

    Console.WriteLine("Ingresa una calificación:\n ");

    while (!double.TryParse(Console.ReadLine(), out nota))
    {
        Console.WriteLine("Valor incorrecto.");
        Console.WriteLine("Ingrese una calificación correcta: ");
    }

    if(nota < 0 || nota > 100)
    {
        Console.WriteLine("La calificación debe estar entre 0 y 100.");
    }

    if(nota >= 90 && nota <=100)
    {
        Console.WriteLine("tu califición es A.");
    } 
    else if(nota >= 80 && nota <= 89)
    {
        Console.WriteLine("tu califición es B.");
    }
    else if(nota >= 70 && nota <= 79)
    {
        Console.WriteLine("tu califición es C.");
    }
    else if(nota >= 60 && nota <= 69)
    {
        Console.WriteLine("tu califición es D.");
    }
    else if(nota >= 0 && nota < 60)
    {
        Console.WriteLine("tu califición es F.");
    }
    Console.WriteLine("-----------------------");
    Console.WriteLine("¿Deseas comparar otro número? (S/N) o (Y/N): ");

    string? respuesta = Console.ReadLine()?.Trim().ToLowerInvariant();

    while(respuesta is not ("s" or "n" or "y"))
    {
        Console.WriteLine("-----------------------");
        Console.WriteLine("Respuesta inválida. Por favor ingresa S/N o Y/N: ");
        respuesta = Console.ReadLine()?.Trim().ToLowerInvariant();
    }
    if(respuesta.ToLower() != "s" && respuesta.ToLower() != "y")
    {
        decision = false;
    }

} while (decision == true);

Console.WriteLine("Fin del programa");