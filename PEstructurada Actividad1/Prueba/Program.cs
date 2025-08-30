internal class Program
{
    private static void Main(string[] args)
    {
        int x, y, suma;
        Console.WriteLine("Hello, World!");
        Console.WriteLine("Programa elaborado por: Denis Ortega");
        Console.WriteLine("Ingrese un numero: ");
        x = Convert.ToInt32(Console.ReadLine());
        y = Convert.ToInt32(Console.ReadLine());

        suma = x + y;

        Console.WriteLine("Resultado: " + suma);

        ///////////////////////////////EJERCICIO 1 //////////////////////////////////////////////
        Console.WriteLine("Ejercicio 1");
        double longitud, ancho = 5, manzana = 1428.8;

        Console.WriteLine("Ingrese la longitud en varas: ");
        longitud = Convert.ToDouble(Console.ReadLine());
        double areaVaras = longitud * ancho;

        double areaManzanas = areaVaras / manzana;

        Console.WriteLine("Area en varas:" + areaVaras);
        Console.WriteLine("Area en manzanas: " + areaManzanas);

        ///////////////////////////EJERCICIO 2/////////////////////////
        double velocidadPromedio;
        int distancia = 40;

        Console.WriteLine("Ingrese la velocidad promedio en Km/h: ");
        velocidadPromedio = Convert.ToDouble(Console.ReadLine());

        double tiempo = distancia / velocidadPromedio;

        Console.WriteLine("Tiempo total de viaje: " + tiempo + "hrs");

        //////////////////////EJERCICIO 3////////////////////////////////
        double velPromedio, tiempoRecorrido;
        Console.WriteLine("Ingrese su velocidad promedio (Km/H): ");
        velPromedio = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese el tiempo recorrido en horas: ");
        tiempoRecorrido = Convert.ToDouble(Console.ReadLine());

        double distanciaRecorrida = velPromedio * tiempoRecorrido;

        Console.WriteLine("Distancia recorrida: " + distanciaRecorrida);
        //////////////////////EJERCICIO 4///////////////////////////////
        double altura;

        Console.WriteLine("Ingrese la longitud del tanque: ");
        longitud = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Ingrese el ancho del tanque: ");
        ancho = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Ingrese la altura del tanque: ");
        altura = Convert.ToDouble(Console.ReadLine());

        double volumenTanque = longitud * ancho * altura;

        Console.WriteLine("El volumen del tanque es: " + volumenTanque);
        //////////////////////////EJERCICIO 5////////////////////////////////
        int vacasMilked;
        double volumenPromedio;

        Console.WriteLine("Ingrese la cantidad de vacas ordeñadas.");
        vacasMilked = Convert.ToInt16(Console.ReadLine());

        Console.WriteLine("Ingrese el volumen promedio por vaca en litros.");
        volumenPromedio = Convert.ToInt16(Console.ReadLine());

        double litrosTotales = vacasMilked * volumenPromedio;

        double baldes = litrosTotales / 20;

        Console.WriteLine($"Litros totales producidos: {litrosTotales}L");
        Console.WriteLine($"Cantidad total de baldes: {baldes:F2}");




    }  



}


