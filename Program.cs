nt ladoA;  // definicion de variables
int ladoB;
int area;

Console.WriteLine("Ingrese el valor del lado A");
ladoA = Convert.ToInt32(Console.ReadLine());    // lectura de datos de lado A

Console.WriteLine("Ingrese el valor del lado B");
ladoB = Convert.ToInt32(Console.ReadLine()); // lectura de datos de lado B 

area = ladoA * ladoB; // calculo del area

Console.WriteLine("El area del rectangulo es: " + area); // impresion del resultado