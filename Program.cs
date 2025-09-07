using System;
using System.Linq;
using System.Collections.Generic;

class Estudiante
{
    public string Nombre { get; set; }
    public double Nota { get; set; }
}

class Program
{
    static void Main()
    {
        List<Estudiante> estudiantes = new List<Estudiante>
        {
            new Estudiante{ Nombre = "Ana", Nota = 75 },
            new Estudiante{ Nombre = "Luis", Nota = 50 },
            new Estudiante{ Nombre = "Carlos", Nota = 90 },
            new Estudiante{ Nombre = "Marta", Nota = 61 }
        };

        var aprobados = from e in estudiantes
                        where e.Nota >= 61
                        select e;

        Console.WriteLine("Estudiantes aprobados (nota ≥ 61):");
        foreach (var est in aprobados)
        {
            Console.WriteLine($"{est.Nombre} - Nota: {est.Nota}");
        }
    }
}
