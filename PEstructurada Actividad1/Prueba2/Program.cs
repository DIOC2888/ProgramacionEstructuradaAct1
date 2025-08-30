// See https://aka.ms/new-console-template for more information
Console.WriteLine("Comprobacion de numero negativo, positivo o cero");
Console.WriteLine("Ingrese un numero: ");
int num;
num = Convert.ToInt32(Console.ReadLine());

if (num > 0)
{
    Console.WriteLine("Su numero es positivo.");
}
else if (num < 0)
{
    Console.WriteLine("Su numero es negativo");
}
else
{
    Console.WriteLine("Su numero es 0");
}

Console.WriteLine("Dia de la semana segun numero.");
Console.WriteLine("Ingrese un numero entre 1 y 7");
num = Convert.ToInt32(Console.ReadLine());
switch (num)
{
    case 1:
        Console.WriteLine("Lunes");
        break;
    case 2:
        Console.WriteLine("Martes");
        break;
    case 3:
        Console.WriteLine("Miercoles");
        break;
    case 4:
        Console.WriteLine("Jueves");
        break;
    case 5:
        Console.WriteLine("Viernes");
        break;
    case 6:
        Console.WriteLine("Sabado");
        break;
    case 7:
        Console.WriteLine("Domigo");
        break;
    default:
        Console.WriteLine("Ingrese un numero entre 1 y 7");
        break;
}

Console.WriteLine("Calificaciones");
Console.WriteLine("Ingrese una calificacion (0 - 100)");
num = Convert.ToInt32(Console.ReadLine());
if (num >= 70)
{
    Console.WriteLine("Aprobó");
}
else if (num >= 50 && num <= 69)
{
    Console.WriteLine("Recuperacion");
}
else if (num < 50)
{
    Console.WriteLine("Reprobado");
}


Console.WriteLine("Calificaciones con switch");
Console.WriteLine("1. Si su nota es menor a 50");
Console.WriteLine("2. Si su nota esta entre 50 y 69");
Console.WriteLine("3. Si su nota es mayor o igual a 70");
Console.WriteLine("Ingrese un numero en base a su caso: ");
num = Convert.ToInt32(Console.ReadLine());
switch (num)
{
    case 1:
        Console.WriteLine("Desaprobado");
        break;
    case 2:

        Console.WriteLine("Reparacion");
        break;
    case 3:
        Console.WriteLine("Aprobo");
        break;
    default:
        Console.WriteLine("Ingrese un numero entre 1 y 3 en base a su nota"); 
}

