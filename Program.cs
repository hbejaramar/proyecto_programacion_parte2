string? opcion;

do {
    string nombreCliente = "";
    string producto = "";
    int precio = 0;

    Console.WriteLine("--- MENU ---");
    Console.WriteLine();
    Console.WriteLine("1. Camistas");
    Console.WriteLine("2. Chandal");
    Console.WriteLine("3. Botas");
    Console.WriteLine("4. Balones");
    Console.WriteLine("5. Salir");
    Console.WriteLine();
    Console.WriteLine("Selecciona una opcion:");
    opcion = Console.ReadLine();

switch (opcion){
        case "1":
            Console.WriteLine("Estas en la seccion de Camistas");
            string? opcionCamisetas;
            do {
                Console.WriteLine("Introduce tu nombre:");
                    nombreCliente = Console.ReadLine() ?? "";
                if (nombreCliente.Trim() == "") {
                    Console.WriteLine("El nombre no puede estar vacio");
                }
                Console.WriteLine("1. Osasuna - 75€");
                Console.WriteLine("2. Barcelona - 90€");
                Console.WriteLine("3. Real Madrid - 90€");
                Console.WriteLine("4. Juventus - 85€");
                Console.WriteLine("5. Arsenal - 85€");
                Console.WriteLine("6. Salir");
                Console.WriteLine();
                opcionCamisetas = Console.ReadLine();
            switch (opcionCamisetas) {
                    case "1":
                        producto = "Camista Osasuna";
                        precio = 75;
                        break;
                    case "2":
                        producto = "Camiseta Barcelona";
                        precio = 90;
                        break;
                    case "3":
                        producto = "Camiseta Real Madrid";
                        precio = 90;
                        break;
                    case "4":
                        producto = "Camiseta Juventus";
                        precio = 85;
                        break;
                    case "5":
                        producto = "Camiseta Arsenal";
                        precio = 85;
                        break;
                    default:
                        Console.WriteLine("Opcion incorrecta.");
                        break;
                }
        } while (opcionCamisetas != "6");
        break;

        case "2":
            Console.WriteLine("Estas en la seccion de Chandal");
            string? opcionChandal;
            do { 
                Console.WriteLine("Introduce tu nombre:");
                    nombreCliente = Console.ReadLine() ?? "";
                if (nombreCliente.Trim() == "") {
                    Console.WriteLine("El nombre no puede estar vacio");
                }
                Console.WriteLine("1. Liverpool - 90€");
                Console.WriteLine("2. PSG - 100€");
                Console.WriteLine("3. Atletico de Madrid - 90€");
                Console.WriteLine("4. Osasuna - 80€");
                Console.WriteLine("5. Salir");
                opcionChandal = Console.ReadLine();
            switch (opcionChandal){
                    case "1":
                        producto = "Chandal Liverpool";
                        precio = 90;
                        break;
                    case "2":
                        producto = "Chandal PSG";
                        precio = 100;
                        break;
                    case "3":
                        producto = "Chandal Atletico de Madrid";
                        precio = 90;
                        break;
                    case "4":
                        producto = "Chandal Osasuna";
                        precio = 80;
                        break;
                    default:
                        Console.WriteLine("Opcion incorrecta");
                        break;
                }
            } while (opcionChandal != "5");
            break;
        
        case "3":
            Console.WriteLine("Estas en la seccion de Botas");
            string? opcionBotas;
            do {
                Console.WriteLine("Introduce tu nombre:");
                    nombreCliente = Console.ReadLine() ?? "";
                if (nombreCliente.Trim() == "") {
                    Console.WriteLine("El nombre no puede estar vacio");
                }
                Console.WriteLine("1. Adidas - 120€");
                Console.WriteLine("2. Nike - 120€");
                Console.WriteLine("3. Puma - 105");
                Console.WriteLine("4. Kipsta - 90€");
                Console.WriteLine("5. Salir");
                opcionBotas = Console.ReadLine();
            switch (opcionBotas) {
                case "1":
                    producto = "Botas Adidas";
                    precio = 120;
                    break;
                case "2":
                    producto = "Botas Nike";
                    precio = 120;
                    break;
                case "3":
                    producto = "Botas Puma";
                    precio = 105;
                    break;
                case "4":
                    producto = "Botas Kipsta";
                    precio = 90;
                    break;
                default:
                    Console.WriteLine("Opcion incorrecta");
                    break;
                }
            } while (opcionBotas != "5");
            break;
        case "4":
            Console.WriteLine("Estas en la seccion de Balones");
            string? opcionBalones;
            do {
                Console.WriteLine("Introduce tu nombre:");
                    nombreCliente = Console.ReadLine() ?? "";
                if (nombreCliente.Trim() == "") {
                    Console.WriteLine("El nombre no puede estar vacio");
                }
                Console.WriteLine("1. Nike - 60€");
                Console.WriteLine("2. Puma - 50€");
                Console.WriteLine("3. Adidas - 70€");
                Console.WriteLine("4. Kipsta - 40€");
                Console.WriteLine("5. Salir");
                opcionBalones = Console.ReadLine();
            switch (opcionBalones) {
                    case "1":
                        producto = "Balon Nike";
                        precio = 60;
                        break;
                    case "2":
                        producto = "Balon Puma";
                        precio = 50;
                        break;
                    case "3":
                        producto = "Balon Adidas";
                        precio = 70;
                        break;
                    case "4":
                        producto = "Balon Kipsta";
                        precio = 40;
                        break;
                    default:
                        Console.WriteLine("Opcion incorrecta");
                        break;
                }
            } while (opcionBalones != "5");
            break;
    }
} while (opcion != "5");

double extras = 0;
double total = 0;

Console.WriteLine("¿Tiene cuenta? s/n:");
if (Console.ReadLine() == "s") {
    extras = 10.00;
}
double subtotal = total + extras;

double descuento = 0;
if (total > 150) {
    descuento = total * 0.10;
}
double totalFinal = subtotal - descuento;