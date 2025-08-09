using System;

// clase que representa un libro
public class Libro
{
    // atributos de la clase libro
    public string Nombre { get; set; }
    public string Autor { get; set; }
    public int AnioEdicion { get; set; }

    public Libro(string nombre, string autor, int anioEdicion)
    {
        this.Nombre = nombre;
        this.Autor = autor;
        this.AnioEdicion = anioEdicion;
    }

    // métodos para acceder a los atributos
    public string nombre
    {
        get => Nombre;
        set => Nombre = value;
    }

    public string autor
    {
        get => Autor;
        set => Autor = value;
    }

    public int anioEdicion
    {
        get => AnioEdicion;
        set
        {
            if (value > 0)
            {
                AnioEdicion = value;
            }
            else
            {
                throw new ArgumentException("El año debe ser mayor que 0");
            }
        }
    }

    public void MostrarInformacion()
    {
        Console.WriteLine($"Nombre: {Nombre}, Autor: {Autor}, Año de edición: {AnioEdicion}");
    }

    public void EvaluarAntiguedad()
    {
        int anioActual = DateTime.Now.Year;
        if ((anioActual - AnioEdicion) < 1)
        {
            Console.WriteLine("El libro tiene menos de un año de antigüedad.");
        }
        else
        {
            Console.WriteLine("El libro tiene más de un año de antigüedad.");
        }
    }
}

// Clase principal para ejecutar el programa
class Program
{
    static void Main(string[] args)
    {
        // código para evaluar un libro según el año
        var miLibro = new Libro("Harry Potter y la Piedra Filosofal", "J.K. Rowling", 2025);
        miLibro.MostrarInformacion();
        miLibro.EvaluarAntiguedad();

        miLibro.anioEdicion = 1997;
        miLibro.MostrarInformacion();
        miLibro.EvaluarAntiguedad();
    }
}
