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
        Console.WriteLine();
        Console.WriteLine("--- TIENDA DE FUTBOL ---");
        Console.WriteLine("1. Nueva venta");
        Console.WriteLine("2. Resumen de la sesion");
        Console.WriteLine("3. Historial");
        Console.WriteLine("4. Informe de actividad");
        Console.WriteLine("0. Salir");
    }

    static int ElegirOpcion(string titulo, string[] nombres)
    {
        Console.WriteLine();
        Console.WriteLine($"--- {titulo} ---");
        for (int i = 0; i < nombres.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {nombres[i]}");
        }
        return LeerOpcion("Elige: ", 1, nombres.Length) - 1;
    }

    static int ElegirDelCatalogo(string titulo, string[] nombres, decimal[] precios)
    {
        Console.WriteLine();
        Console.WriteLine($"--- {titulo} ---");
        for (int i = 0; i < nombres.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {nombres[i]} - {precios[i]:0.00} €");
        }
        return LeerOpcion("Elige: ", 1, nombres.Length) - 1;
    }
    static List<int> ElegirComplementos(string[] nombres, decimal[] precios, decimal precioProducto)
    {
        List<int> seleccion = new List<int>();
        int accion;
        do
        {
            Console.WriteLine();
            Console.WriteLine("--- COMPLEMENTOS ---");
            Console.WriteLine("1. Anadir");
            Console.WriteLine("2. Quitar");
            Console.WriteLine("0. Continuar");
            accion = LeerOpcion("Elige: ", 0, 2);

            if (accion != 0)
            {
                int indice = ElegirDelCatalogo("COMPLEMENTOS DISPONIBLES", nombres, precios);

                if (accion == 1)
                {
                    if (seleccion.Contains(indice))
                    {
                        Console.WriteLine("Ese complemento ya esta anadido.");
                    }
                    else
                    {
                        seleccion.Add(indice);
                    }
                }
                else if (!seleccion.Remove(indice))
                {
                    Console.WriteLine("Ese complemento no estaba anadido.");
                }

                decimal provisional = precioProducto + SumarComplementos(seleccion, precios);
                Console.WriteLine($"Complementos: {seleccion.Count} | Total provisional: {provisional:0.00} €");
            }
        } while (accion != 0);

        return seleccion;
    }

    static decimal SumarComplementos(List<int> seleccion, decimal[] precios)
    {
        decimal suma = 0;
        foreach (int indice in seleccion)
        {
            suma += precios[indice];
        }
        return suma;
    }

    static decimal CalcularDescuento(decimal importe)
    {
        if (importe > 150)
        {
            return importe * 0.10m;
        }
        return 0;
    }

    static decimal CalcularTotal(decimal precioProducto, decimal extras, decimal envio, bool tieneCuenta)
    {
        decimal importe = precioProducto + extras;
        decimal total = importe - CalcularDescuento(importe) + envio;
        if (tieneCuenta)
        {
            total -= 10;
        }
        return total;
    }

    static string PrepararDesglose(decimal precioProducto, decimal extras, decimal envio, bool tieneCuenta, decimal total)
    {
        decimal descuento = CalcularDescuento(precioProducto + extras);
        decimal descuentoCuenta = 0;
        if (tieneCuenta)
        {
            descuentoCuenta = 10;
        }

        return $"Producto: {precioProducto:0.00} €\n" +
            $"Complementos: {extras:0.00} €\n" +
            $"Descuento 10%: -{descuento:0.00} €\n" +
            $"Descuento cuenta: -{descuentoCuenta:0.00} €\n" +
            $"Envio: {envio:0.00} €\n" +
            $"TOTAL: {total:0.00} €";
    }

    static decimal CobrarImporte(decimal total)
    {
        while (true)
        {
            decimal entregado = decimal.Parse(LeerTextoObligatorio("Importe entregado (€): "));
            if (entregado >= total)
            {
                return entregado;
            }
            Console.WriteLine($"Pago insuficiente. El total es {total:0.00} €.");
        }
    }

    static void NuevaVenta(int categoria, string nombreCategoria, string[] nombres, decimal[] precios,
        string[] complementos, decimal[] preciosComplementos,
        string[] modalidades, decimal[] preciosModalidades,
        List<string> clientes, List<decimal> totales,
        Dictionary<int, string> justificantes, int[,] informe)
    {
        string cliente = LeerTextoObligatorio("Introduce tu nombre: ");
        int producto = ElegirDelCatalogo(nombreCategoria, nombres, precios);
        List<int> seleccion = ElegirComplementos(complementos, preciosComplementos, precios[producto]);

    int modalidad = ElegirDelCatalogo("MODALIDAD", modalidades, preciosModalidades);
        string direccion = "";
        if (modalidad == 1)
        {
            direccion = LeerTextoObligatorio("Introduce la direccion de entrega: ");
        }

        bool tieneCuenta = LeerSiNo("¿Tiene cuenta? (s/n): ");

        decimal extras = SumarComplementos(seleccion, preciosComplementos);
        decimal envio = preciosModalidades[modalidad];
        decimal total = CalcularTotal(precios[producto], extras, envio, tieneCuenta);
        string desglose = PrepararDesglose(precios[producto], extras, envio, tieneCuenta, total);

            Console.WriteLine();
            Console.WriteLine(desglose);
            if (!LeerSiNo("¿Confirmar la venta? (s/n): "))
            {
                Console.WriteLine("Venta cancelada.");
                return;
            }

            decimal entregado = CobrarImporte(total);

            int numero = totales.Count + 1;
        string justificante = PrepararJustificante(numero, cliente, $"{nombreCategoria} {nombres[producto]}", seleccion, complementos, modalidades[modalidad], direccion, desglose, entregado, entregado - total);
        clientes.Add(cliente);
        totales.Add(total);
        justificantes.Add(numero, justificante);
        informe[categoria, modalidad]++;

        Console.WriteLine();
        Console.WriteLine(justificante);
    }

    string texto = $"===== JUSTIFICANTE N.º {numero} =====\n" + $"Cliente: {cliente}\n" + $"Producto: {producto}\n" + "Complementos:";

        if (seleccion.Count == 0)
        {
            texto += " ninguno";
        }
        foreach (int indice in seleccion)
        {
            texto += $"\n  - {complementos[indice]}";
        }

        texto += $"\nModalidad: {modalidad}";
        if (direccion != "")
        {
            texto += $"\nDireccion: {direccion}";
        }

        texto += $"\n{desglose}\nEntregado: {entregado:0.00} €\nCambio: {cambio:0.00} €";
        return texto;


    static decimal SumarTotales(List<decimal> totales)
    {
        decimal suma = 0;
        foreach (decimal total in totales)
        {
            suma += total;
        }
        return suma;
    }

    static void MostrarResumen(List<string> clientes, List<decimal> totales)
    {
        Console.WriteLine();
        if (totales.Count == 0)
        {
            Console.WriteLine("Todavia no hay ventas.");
            return;
        }

        int maximo = 0;
        for (int i = 1; i < totales.Count; i++)
        {
            // Con > (y no >=) en caso de empate se queda la primera
            if (totales[i] > totales[maximo])
            {
                maximo = i;
            }
        }

        decimal suma = SumarTotales(totales);
        Console.WriteLine($"Ventas confirmadas: {totales.Count}");
        Console.WriteLine($"Recaudacion: {suma:0.00} €");
        Console.WriteLine($"Media: {suma / totales.Count:0.00} €");
        Console.WriteLine($"Venta mas cara: {totales[maximo]:0.00} € ({clientes[maximo]})");
    }

        static ​void MostrarHistorial(List<string> clientes, List<decimal> totales, Dictionary<int, string> justificantes)    {
        Console.WriteLine();
        if (totales.Count == 0)
        {
            Console.WriteLine("Todavia no hay ventas.");
            return;
        }

        for (int i = 0; i < totales.Count; i++)
        {
            Console.WriteLine($"N.º {i + 1} - {clientes[i]} - {totales[i]:0.00} €");
        }

        int numero;
        do
        {
            numero = int.Parse(LeerTextoObligatorio("Numero de justificante (0 para volver): "));
            if (justificantes.ContainsKey(numero))
            {
                Console.WriteLine(justificantes[numero]);
            }
            else if (numero != 0)
            {
                Console.WriteLine("No existe ninguna venta con ese numero.");
            }
        } while (numero != 0);
    }

    static void MostrarInforme(int[,] informe, string[] categorias, string[] modalidades)
    {
        Console.WriteLine();
        Console.WriteLine("--- INFORME DE ACTIVIDAD ---");
        int totalSesion = 0;

        // Filas: categorias
        for (int f = 0; f < informe.GetLength(0); f++)
        {
            int totalCategoria = 0;
            Console.WriteLine($"{categorias[f]}:");
            for (int c = 0; c < informe.GetLength(1); c++)
            {
                Console.WriteLine($"  {modalidades[c]}: {informe[f, c]}");
                totalCategoria += informe[f, c];
            }
            Console.WriteLine($"  Total {categorias[f]}: {totalCategoria}");
            totalSesion += totalCategoria;
        }

        Console.WriteLine();
        for (int c = 0; c < informe.GetLength(1); c++)
        {
            int totalModalidad = 0;
            for (int f = 0; f < informe.GetLength(0); f++)
            {
                totalModalidad += informe[f, c];
            }
            Console.WriteLine($"Total {modalidades[c]}: {totalModalidad}");
        }
        Console.WriteLine($"TOTAL SESION: {totalSesion}");
}
