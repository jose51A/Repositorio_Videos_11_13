// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

Console.WriteLine("Jose Rodriguez ID");
//Declaración de variables
int altura = 171;
int edad = 21;
string nombre = "Jose Rodriguez";
string informacion = "Nació en Penonomé, es estudiante de programación";
var hobby = "Pasear";

//Creación de la tarjeta de identificación
string tarjetaDeIdentificacion = $"La información de {nombre} es la siguiente \n"+
    $"Su edad es {edad}\n" +
    $"su altura es de {altura} cms\n"+
    $"Información relevante: {informacion} \n"+
    $"Además, su hobby es: {hobby}";

//Impresión de la tarjeta de identificación
Console.WriteLine(tarjetaDeIdentificacion);
