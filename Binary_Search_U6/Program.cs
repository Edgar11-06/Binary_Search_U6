using System;

class BusquedaBinaria
{
    static void Main()
    {
        int[] datos = new int[10];
        Random rnd = new Random();

        for (int i = 0; i < datos.Length; i++)
            datos[i] = rnd.Next(1, 100);

        Array.Sort(datos);

        int buscar = datos[6];
        int inicio = 0, fin = datos.Length - 1;
        int posicion = -1;

        while (inicio <= fin)
        {
            int medio = (inicio + fin) / 2;

            if (datos[medio] == buscar)
            {
                posicion = medio;
                break;
            }
            else if (buscar < datos[medio])
                fin = medio - 1;
            else
                inicio = medio + 1;
        }

        Console.WriteLine("Arreglo ordenado:");
        foreach (int n in datos)
            Console.Write(n + " ");

        Console.WriteLine("\nElemento a buscar: " + buscar);

        if (posicion != -1)
            Console.WriteLine("Elemento encontrado en la posición: " + posicion);
        else
            Console.WriteLine("Elemento no encontrado");
    }
}

