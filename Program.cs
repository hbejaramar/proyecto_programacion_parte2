using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string[] categorias = { "Camisetas", "Chandal", "Botas", "Balones" };

        string[] camisetas = { "Osasuna", "Barcelona", "Real Madrid", "Juventus", "Arsenal" };
        decimal[] preciosCamisetas = { 75, 90, 90, 85, 85 };

        string[] chandals = { "Liverpool", "PSG", "Atletico de Madrid", "Osasuna" };
        decimal[] preciosChandals = { 90, 100, 90, 80 };

        string[] botas = { "Adidas", "Nike", "Puma", "Kipsta" };
        decimal[] preciosBotas = { 120, 120, 105, 90 };

        string[] balones = { "Nike", "Puma", "Adidas", "Kipsta" };
        decimal[] preciosBalones = { 60, 50, 70, 40 };

        string[] complementos = { "Personalizacion con nombre", "Calcetines", "Bolsa de deporte", "Envoltorio de regalo" };
        decimal[] preciosComplementos = { 15, 10, 12, 3 };

        string[] modalidades = { "Recogida en tienda", "Envio a domicilio" };
        decimal[] preciosModalidades = { 0, 5 };

        List<string> clientes = new List<string>();
        List<decimal> totales = new List<decimal>();
        Dictionary<int, string> justificantes = new Dictionary<int, string>();
        int[,] informe = new int[categorias.Length, modalidades.Length];

        int opcion;
        do
        {
            MostrarMenu();
            opcion = LeerOpcion("Selecciona una opcion: ", 0, 4);

            switch (opcion)
            {
                case 1:
                    int categoria = ElegirOpcion("CATEGORIAS", categorias);
                    string[] nombres;
                    decimal[] precios;

                    switch (categoria)
                    {
                        case 0:
                            nombres = camisetas;
                            precios = preciosCamisetas;
                            break;
                        case 1:
                            nombres = chandals;
                            precios = preciosChandals;
                            break;
                        case 2:
                            nombres = botas;
                            precios = preciosBotas;
                            break;
                        default:
                            nombres = balones;
                            precios = preciosBalones;
                            break;
                    }

                    NuevaVenta(categoria, categorias[categoria], nombres, precios, complementos, preciosComplementos, modalidades, preciosModalidades, clientes, totales, justificantes, informe);
                    break;
                case 2:
                    MostrarResumen(clientes, totales);
                    break;
                case 3:
                    MostrarHistorial(clientes, totales, justificantes);
                    break;
                case 4:
                    MostrarInforme(informe, categorias, modalidades);
                    break;
                }
            } while (opcion != 0);

            Console.WriteLine();
            Console.WriteLine($"Ventas realizadas: {totales.Count}");
            Console.WriteLine($"Total acumulado: {SumarTotales(totales):0.00} €");
    }

    static string LeerTextoObligatorio(string mensaje)
    {
        string texto;
        do
        {
            Console.Write(mensaje);
            texto = (Console.ReadLine() ?? "").Trim();
            if (texto == "")
            {
                Console.WriteLine("El texto no puede estar vacio.");
            }
        } while (texto == "");
        return texto;
    }

    static int LeerOpcion(string mensaje, int minimo, int maximo)
    {
        while (true)
        {
            string texto = LeerTextoObligatorio(mensaje);
            for (int i = minimo; i <= maximo; i++)
            {
                if (texto == i.ToString())
                {
                    return i;
                }
            }
            Console.WriteLine($"Opcion incorrecta. Escribe un numero del {minimo} al {maximo}.");
        }
    }

    static bool LeerSiNo(string mensaje)
    {
        while (true)
        {
            string respuesta = LeerTextoObligatorio(mensaje).ToLower();
            if (respuesta == "s")
            {
                return true;
            }
            if (respuesta == "n")
            {
                return false;
            }
            Console.WriteLine("Responde s o n.");
        }
    }

    static void MostrarMenu()
    {
        
    }
}

