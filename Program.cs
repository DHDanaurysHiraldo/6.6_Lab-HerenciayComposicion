using _6_6_Lab_HerenciayComposicion.Modelos;
namespace _6_6_Lab_HerenciayComposicion;

internal class Program
{
    static void Main(string[] args)
    {
        Departamento departamento = new Departamento("Tecnología");

        Empleado empleado = new Empleado("63", "Juan Ulises", 48000);
        Desarrollador desarrolladorJava = new Desarrollador("96", "Manuel Titin", 86000, "Java");
        Desarrollador desarrolladorCsharp = new Desarrollador("128", "Danaurys Hiraldo", 80000, "C#");

        departamento.Agregar(empleado);
        departamento.Agregar(desarrolladorCsharp);
        departamento.Agregar(desarrolladorJava);


        Console.WriteLine(" - - - 6.6 Laboratorio Herencia y Composición - - - ");
        Console.WriteLine($"Nombre del Departamento: {departamento.Nombre}");
        Console.WriteLine($"No. de empleados: {departamento.ObtenerEmpleados().Count}");
        Console.WriteLine();
        foreach (var empleados in departamento.ObtenerEmpleados())
        {
            Console.WriteLine(empleados.ObtenerDetalle()); 
        }

    }
}
