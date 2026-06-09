


// funciones y metodos

using System.ComponentModel;

int n1, n2, resultado;  // variables globales
n1 = 0;
n2 = 0;
resultado = 0;

void sumar()   // metodo
{
    resultado = n1 + n2;
    Console.WriteLine("La suma es: " + resultado);
}

void restar(int num1, int num2)  //metodo con parametros
{
    resultado = num1 - num2;
    Console.WriteLine("La resta es: " + resultado);
}

int multiplicar()  // metodo con parametros y valor de retorno
{
    resultado = n1 * n2;
    return resultado;
}

//Func<int, int, int> multiplicar = (n1, n2) => n1 * n2;  // funcion lambda

int division(int num1, int num2)  // metodo con parametros y valor de retorno
{
   
    try
    {
        resultado = num1 / num2;
        return resultado;
    }
    catch (DivideByZeroException)
    {
        Console.WriteLine("Error: División por cero");
        return 1;
    }

}


void solicitarDatos()  // metodo para solicitar datos al usuario
{
    Console.WriteLine("Ingrese el primer número:");
    n1 = int.Parse(Console.ReadLine());
    Console.WriteLine("Ingrese el segundo número:");
    n2 = int.Parse(Console.ReadLine());
}

void menu()  // metodo para mostrar el menu
{
    int opcion = 0;
    do
    {
        Console.WriteLine("Seleccione una operación:");
        Console.WriteLine("1. Sumar");
        Console.WriteLine("2. Restar");
        Console.WriteLine("3. Multiplicar");
        Console.WriteLine("4. Dividir");
        Console.WriteLine("5. Salir");
        Console.WriteLine("Digite una opcion");
        int.TryParse(Console.ReadLine(), out opcion);
        switch (opcion)
        {
            case 1:
                solicitarDatos();
                sumar();
                break;
            case 2:
                solicitarDatos();
                restar(n1, n2);
                break;
            case 3:
                solicitarDatos();
                Console.WriteLine("La multiplicación es: " + multiplicar());
                break;
            case 4:
                solicitarDatos();
                Console.WriteLine("La division es: " + division(n1, n2));
                break;
            case 5:
                break;


            default: break;
        }

    } while (opcion != 5);

}


menu();