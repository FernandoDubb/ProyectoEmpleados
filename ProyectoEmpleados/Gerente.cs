public class Gerente : Empleado
{
    public double BonoAnual { get; set; }

    public override double CalcularSalarioAnual()
    {
        return (SalarioBase * 12) + BonoAnual;
    }

    public override void MostrarInformacion()
    {
        Console.WriteLine($"Gerente: {Nombre}, ID: {ID}, Salario Base: {SalarioBase}, Bono: {BonoAnual}");
    }
}
