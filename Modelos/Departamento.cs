namespace _6_6_Lab_HerenciayComposicion.Modelos;

internal class Departamento
{
    public string Nombre { get; private set; }
    private readonly List<Empleado> _empleados;


    public void Agregar(Empleado empleado)
    {
        if (empleado == null)
            throw new ArgumentNullException(nameof(empleado), "Operación inválida: el empleado es obligatorio.");

        _empleados.Add(empleado);
    }
  
}


