namespace _6_6_Lab_HerenciayComposicion.Modelos;

internal class Desarrollador : Empleado
{
    public string LenguajePrincipal { get; private set; }

    public Desarrollador(string id, string nombre, decimal salarioBase, string lenguajePrincipal) : base (id, nombre, salarioBase)
    {
        LenguajePrincipal = lenguajePrincipal;
    }

    public override string ObtenerDetalle()
    {
        return $"{base.ObtenerDetalle()} | Lenguaje: {LenguajePrincipal}";
    }

}
