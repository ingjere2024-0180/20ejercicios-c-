using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("20 ejercicios con if/else y switch\n");
            Console.WriteLine("0. Salir");
            Console.WriteLine("1. Número positivo, negativo o cero");
            Console.WriteLine("2. Número par o impar");
            Console.WriteLine("3. Mayor de edad");
            Console.WriteLine("4. Múltiplo de 5");
            Console.WriteLine("5. Descuento por edad");
            Console.WriteLine("6. Calificación aprobatoria");
            Console.WriteLine("7. Día de la semana");
            Console.WriteLine("8. Número mayor entre dos");
            Console.WriteLine("9. Mayor entre tres números");
            Console.WriteLine("10. Clasificación de ángulos");
            Console.WriteLine("11. Cálculo de impuestos");
            Console.WriteLine("12. Clasificación de números");
            Console.WriteLine("13. Verificación de año bisiesto");
            Console.WriteLine("14. Conversión de calificaciones");
            Console.WriteLine("15. Comparación de tres longitudes (triángulo)");
            Console.WriteLine("16. Calculadora de descuentos");
            Console.WriteLine("17. Tipo de triángulo");
            Console.WriteLine("18. Evaluación de temperatura");
            Console.WriteLine("19. Conversión de horas a turnos");
            Console.WriteLine("20. Clasificación de IMC\n");

            int opcion = ReadInt("Elige una opción (0-20): ");
            Console.WriteLine();

            if (opcion == 0) break;

            switch (opcion)
            {
                case 1: Ej1_PosNegZero(); break;
                case 2: Ej2_ParImpar(); break;
                case 3: Ej3_MayorEdad(); break;
                case 4: Ej4_Multiplo5(); break;
                case 5: Ej5_DescuentoEdad(); break;
                case 6: Ej6_CalificacionAprobatoria(); break;
                case 7: Ej7_DiaSemana(); break;
                case 8: Ej8_MayorEntreDos(); break;
                case 9: Ej9_MayorEntreTres(); break;
                case 10: Ej10_ClasificacionAngulo(); break;
                case 11: Ej11_CalculoImpuestos(); break;
                case 12: Ej12_ClasificacionNumeros(); break;
                case 13: Ej13_AnioBisiesto(); break;
                case 14: Ej14_ConversionCalificaciones(); break;
                case 15: Ej15_PuedeFormarTriangulo(); break;
                case 16: Ej16_CalculadoraDescuentos(); break;
                case 17: Ej17_TipoTriangulo(); break;
                case 18: Ej18_EvaluacionTemperatura(); break;
                case 19: Ej19_ConversionHorasATurnos(); break;
                case 20: Ej20_ClasificacionIMC(); break;
                default: Console.WriteLine("Opción inválida."); break;
            }

            Console.WriteLine("\nPresiona Enter para continuar...");
            Console.ReadLine();
            Console.Clear();
        }
    }

    static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string s = Console.ReadLine();
            if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out int v)) return v;
            Console.WriteLine("Entrada inválida. Intenta de nuevo.");
        }
    }

    static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string s = Console.ReadLine();
            if (double.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out double v)) return v;
            Console.WriteLine("Entrada inválida. Usa punto para decimales y vuelve a intentar.");
        }
    }

    // 1
    static void Ej1_PosNegZero()
    {
        double n = ReadDouble("Ingresa un número: ");
        if (n > 0) Console.WriteLine("El número es positivo.");
        else if (n < 0) Console.WriteLine("El número es negativo.");
        else Console.WriteLine("El número es cero.");
    }

    // 2
    static void Ej2_ParImpar()
    {
        int n = ReadInt("Ingresa un número entero: ");
        Console.WriteLine(n % 2 == 0 ? "El número es par." : "El número es impar.");
    }

    // 3
    static void Ej3_MayorEdad()
    {
        int edad = ReadInt("Ingresa la edad: ");
        Console.WriteLine(edad >= 18 ? "Es mayor de edad." : "Es menor de edad.");
    }

    // 4
    static void Ej4_Multiplo5()
    {
        int n = ReadInt("Ingresa un número: ");
        Console.WriteLine(n % 5 == 0 ? "Es múltiplo de 5." : "No es múltiplo de 5.");
    }

    // 5
    static void Ej5_DescuentoEdad()
    {
        int edad = ReadInt("Ingresa la edad: ");
        if (edad > 60) Console.WriteLine("Aplica descuento del 50%.");
        else Console.WriteLine("No aplica descuento.");
    }

    // 6
    static void Ej6_CalificacionAprobatoria()
    {
        int cal = ReadInt("Ingresa la calificación (0-100): ");
        if (cal < 0 || cal > 100) Console.WriteLine("Calificación fuera de rango.");
        else Console.WriteLine(cal >= 60 ? "Aprobó." : "Reprobó.");
    }

    // 7
    static void Ej7_DiaSemana()
    {
        int d = ReadInt("Ingresa un número (1-7): ");
        string dia = d switch
        {
            1 => "Lunes",
            2 => "Martes",
            3 => "Miércoles",
            4 => "Jueves",
            5 => "Viernes",
            6 => "Sábado",
            7 => "Domingo",
            _ => "Número fuera de rango"
        };
        Console.WriteLine(dia);
    }

    // 8
    static void Ej8_MayorEntreDos()
    {
        double a = ReadDouble("Ingresa primer número: ");
        double b = ReadDouble("Ingresa segundo número: ");
        if (a > b) Console.WriteLine("El primero es mayor.");
        else if (b > a) Console.WriteLine("El segundo es mayor.");
        else Console.WriteLine("Ambos son iguales.");
    }

    // 9
    static void Ej9_MayorEntreTres()
    {
        double a = ReadDouble("Número 1: ");
        double b = ReadDouble("Número 2: ");
        double c = ReadDouble("Número 3: ");
        double mayor = Math.Max(a, Math.Max(b, c));
        Console.WriteLine($"El mayor es: {mayor}");
    }

    // 10
    static void Ej10_ClasificacionAngulo()
    {
        double ang = ReadDouble("Ingresa el ángulo en grados: ");
        if (ang < 0 || ang > 360) Console.WriteLine("Ángulo fuera de rango (0-360).");
        else if (ang == 90) Console.WriteLine("Recto (90°).");
        else if (ang == 180) Console.WriteLine("Llano (180°).");
        else if (ang > 0 && ang < 90) Console.WriteLine("Agudo (<90°).");
        else if (ang > 90 && ang < 180) Console.WriteLine("Obtuso (>90° y <180°).");
        else Console.WriteLine("Otro tipo de ángulo.");
    }

    // 11
    static void Ej11_CalculoImpuestos()
    {
        double salario = ReadDouble("Ingresa salario mensual: ");
        double impuesto = 0;
        if (salario < 10000) impuesto = 0;
        else if (salario <= 30000) impuesto = 0.10;
        else impuesto = 0.20;
        double monto = salario * impuesto;
        Console.WriteLine($"Impuesto: {impuesto * 100}% -> {monto:F2}");
    }

    // 12
    static void Ej12_ClasificacionNumeros()
    {
        double a = ReadDouble("Número 1: ");
        double b = ReadDouble("Número 2: ");
        double c = ReadDouble("Número 3: ");
        if (a == 0 || b == 0 || c == 0) Console.WriteLine("Hay ceros.");
        else if (a > 0 && b > 0 && c > 0) Console.WriteLine("Todos positivos.");
        else if (a < 0 && b < 0 && c < 0) Console.WriteLine("Todos negativos.");
        else Console.WriteLine("Mixtos (positivos y negativos).");
    }

    // 13
    static void Ej13_AnioBisiesto()
    {
        int anio = ReadInt("Ingresa un año: ");
        bool bisiesto = (anio % 4 == 0 && anio % 100 != 0) || (anio % 400 == 0);
        Console.WriteLine(bisiesto ? "Es bisiesto." : "No es bisiesto.");
    }

    // 14
    static void Ej14_ConversionCalificaciones()
    {
        int cal = ReadInt("Ingresa calificación (0-100): ");
        if (cal < 0 || cal > 100) { Console.WriteLine("Calificación fuera de rango."); return; }
        string letra = cal switch
        {
            >= 90 => "A",
            >= 80 => "B",
            >= 70 => "C",
            >= 60 => "D",
            _ => "F"
        };
        Console.WriteLine($"Letra: {letra}");
    }

    // 15
    static void Ej15_PuedeFormarTriangulo()
    {
        double a = ReadDouble("Lado 1: ");
        double b = ReadDouble("Lado 2: ");
        double c = ReadDouble("Lado 3: ");
        bool puede = a + b > c && a + c > b && b + c > a;
        Console.WriteLine(puede ? "Pueden formar un triángulo." : "No pueden formar un triángulo.");
    }

    // 16
    static void Ej16_CalculadoraDescuentos()
    {
        double precio = ReadDouble("Ingresa el precio: ");
        double descuento = 0;
        if (precio < 50) descuento = 0;
        else if (precio <= 100) descuento = 0.05;
        else descuento = 0.10;
        double total = precio * (1 - descuento);
        Console.WriteLine($"Descuento: {descuento * 100}% -> Precio final: {total:F2}");
    }

    // 17
    static void Ej17_TipoTriangulo()
    {
        double a = ReadDouble("Lado 1: ");
        double b = ReadDouble("Lado 2: ");
        double c = ReadDouble("Lado 3: ");
        if (!(a + b > c && a + c > b && b + c > a)) { Console.WriteLine("No forman triángulo."); return; }
        if (a == b && b == c) Console.WriteLine("Equilátero.");
        else if (a == b || b == c || a == c) Console.WriteLine("Isósceles.");
        else Console.WriteLine("Escaleno.");
    }

    // 18
    static void Ej18_EvaluacionTemperatura()
    {
        double t = ReadDouble("Temperatura (°C): ");
        if (t < 0) Console.WriteLine("Hace mucho frío");
        else if (t <= 20) Console.WriteLine("Clima fresco");
        else if (t <= 30) Console.WriteLine("Clima agradable");
        else Console.WriteLine("Hace mucho calor");
    }

    // 19
    static void Ej19_ConversionHorasATurnos()
    {
        int h = ReadInt("Hora (0-23): ");
        if (h < 0 || h > 23) { Console.WriteLine("Hora fuera de rango."); return; }
        string turno = (h >= 6 && h <= 11) ? "Mañana"
            : (h >= 12 && h <= 17) ? "Tarde"
            : (h >= 18 && h <= 23) ? "Noche"
            : "Madrugada";
        Console.WriteLine(turno);
    }

    // 20
    static void Ej20_ClasificacionIMC()
    {
        double peso = ReadDouble("Peso (kg): ");
        double altura = ReadDouble("Altura (m): ");
        if (altura <= 0) { Console.WriteLine("Altura inválida."); return; }
        double imc = peso / (altura * altura);
        string clas = imc < 18.5 ? "Bajo peso"
            : imc < 25 ? "Normal"
            : imc < 30 ? "Sobrepeso"
            : "Obesidad";
        Console.WriteLine($"IMC: {imc:F2} -> {clas}");
    }
}
