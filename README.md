# proyecto_programacion_parte2

Tienda de fútbol

Aplicación de consola en C# para registrar las ventas de una tienda de fútbol: camisetas, chándals, botas y balones. Es la ampliación (UT3) del proyecto de la UT2, organizada en métodos y estructuras de datos.

Menú principal

Cómo ejecutarlo
Instala el SDK de .NET.
Descarga o clona este repositorio.
Abre una terminal en la carpeta del proyecto y escribe:
dotnet run
Menú principal
Opción	Qué hace
1. Nueva venta	Registra una venta y muestra el justificante
2. Resumen de la sesión	Número de ventas, recaudación, media y venta más cara
3. Historial	Lista las ventas y busca justificantes por número
4. Informe de actividad	Recuento de ventas por categoría y modalidad
0. Salir	Muestra las ventas realizadas y el total acumulado

Los datos se guardan en memoria, así que se pierden al cerrar el programa.

Catálogo
Camisetas	Precio	Chándals	Precio
Osasuna	75 €	Liverpool	90 €
Barcelona	90 €	PSG	100 €
Real Madrid	90 €	Atlético de Madrid	90 €
Juventus	85 €	Osasuna	80 €
Arsenal	85 €		
Botas	Precio	Balones	Precio
Adidas	120 €	Nike	60 €
Nike	120 €	Puma	50 €
Puma	105 €	Adidas	70 €
Kipsta	90 €	Kipsta	40 €
Complemento	Precio
Personalización con nombre	15 €
Calcetines	10 €
Bolsa de deporte	12 €
Envoltorio de regalo	3 €
Reglas
Los complementos son opcionales, se pueden añadir y quitar y no se repiten.
Recogida en tienda: 0 €. Envío a domicilio: 5 € y se pide la dirección.
Descuento del 10 % si el producto más los complementos supera 150 €.
Descuento de 10 € con cuenta de cliente.
Si el pago es insuficiente, se vuelve a pedir el importe.
Estructuras de datos
Estructura	Qué guarda	Dónde se usa
Arrays	Nombres y precios de productos, complementos y modalidades	ElegirDelCatalogo
List<T>	Complementos elegidos, clientes y totales	ElegirComplementos, MostrarResumen, MostrarHistorial
Dictionary<int, string>	Justificante de cada número de venta	NuevaVenta, MostrarHistorial
Matriz int[,]	Ventas por categoría y modalidad	NuevaVenta, MostrarInforme
Métodos principales
Método	Función
Main	Prepara los datos y controla el menú
LeerTextoObligatorio, LeerOpcion, LeerSiNo	Piden y comprueban los datos
NuevaVenta	Coordina una venta y la registra
ElegirComplementos	Añade y quita complementos
CalcularTotal	Calcula el total con descuentos y envío
CobrarImporte	Comprueba el pago
PrepararJustificante	Crea el texto del justificante
Capturas
Venta con recogida en tienda

Venta con recogida

Venta a domicilio con pago insuficiente

Venta a domicilio

Resumen de la sesión

Resumen

Historial

Historial

Informe de actividad

Informe

Pruebas
Venta	Datos	Total esperado
Ana	Camiseta Osasuna, recogida, sin cuenta	75,00 €
Leo	Botas Adidas, personalización y bolsa, envío, con cuenta (primero paga 100 €)	142,00 €
