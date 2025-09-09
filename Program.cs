//Console.WriteLine("Hello, World!");


//Declaración e inicialización de variables booleanas
var (valor1, valor2, valor3) = (true, true, false);


//Operadores logicos AND
bool resultAnd = valor1 && valor2 && valor3;
Console.WriteLine("Resultado de los operadores logicos AND");
Console.WriteLine(resultAnd);

//Operadores logicos OR
bool resultOr = valor1 || valor2 || valor3;
Console.WriteLine("Resultado de los operadores logicos OR");
Console.WriteLine(resultOr);

//Operadores logicos AND Y OR
bool resultAndOr = (valor1 && valor2) || valor3;
Console.WriteLine("Resultado de los operadores logicos AND y OR");
Console.WriteLine(resultAndOr);

//Operadores logicos NOT
bool resultNot = !valor1;
Console.WriteLine("Resultado de los operadores logicos NOT");
Console.WriteLine(resultNot);

//Operadores logicos XOR
bool resultXor = (valor1 ^ valor2) ^ valor3;
Console.WriteLine("Resultado de los operadores logicos XOR");
Console.WriteLine(resultXor);

