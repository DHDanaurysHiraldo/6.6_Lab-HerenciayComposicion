namespace _6_6_Lab_HerenciayComposicion.Modelos;

internal class Empleado
{
    public string Id { get; }
    public string Nombre { get; private set; }
    public decimal SalarioBase { get; private set; }

    public Empleado(string id, string nombre, decimal salarioBase)
    {
        Id = id;
        Nombre = nombre;
        SalarioBase = salarioBase;
    }

    public virtual string ObtenerDetalle()
    {
        return $"{Id} | {Nombre} | RD$ {SalarioBase:N2}";
    }



}
