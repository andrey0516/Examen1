string[] libros = new string[5] { "El principito", "Harry Poter", "La Odisea", "Cien años de soledad", "1984" };

Console.WriteLine("Esta es la lista de libros: ");

for ( int i = 0; i < libros.Length; i++ )
{
    Console.WriteLine(i + 0 + ". " + libros[i]);
}

var fila = 5;
var col = 3;

Console.WriteLine(" ");

int[,] matriz = new int[fila, col];

matriz[0,0] = 0;
matriz[1,0] = 1;
matriz[2, 0] = 2;
matriz[3,0] = 3;
matriz[4,0] = 4;

matriz[0, 1] = 23;
matriz[1, 1] = 9;
matriz[2, 1] = 2;
matriz[3, 1] = 65;
matriz[4, 1] = 12;

matriz[0, 2] = 0;
matriz[1, 2] = 1;
matriz[2, 2] = 2;
matriz[3, 2] = 0;
matriz[4, 2] = 2;

for (int f = 0; f < fila; f++)
{
    for (int c = 0; c < col; c++)
    {
        Console.Write(matriz[f, c] + " ");
    }
    Console.WriteLine();
}

Console.WriteLine();
Console.WriteLine(" Primera columna: Indice del item.");
Console.WriteLine(" Segunda columna: Cantidad de dias prestados.");
Console.WriteLine(" Tercera columna: Disponibilidad (0 = Disponible, 1 = Prestado, 2 = Atrasado.).");
