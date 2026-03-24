// See https://aka.ms/new-console-template for more information
using listaenlazada;
Console.WriteLine("Hello, World!");

Locomotora a = new Locomotora();
Vagon v1 = new Vagon(1);
Vagon v2 = new Vagon(2);
a.Primero = v1;
v1.Sig = v2;
a.Imprime();
Console.WriteLine();

Vagon v3 = new Vagon(3);
a.Primero = v3;
v3.Sig = v1;
a.Imprime();

