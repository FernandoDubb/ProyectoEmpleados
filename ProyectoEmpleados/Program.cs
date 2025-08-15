class Program
{
    static void Main(string[] args)
    {
        Gerente g = new Gerente { Nombre = "Carlos", ID = 1, SalarioBase = 5000, BonoAnual = 12000 };
        Desarrollador d = new Desarrollador { Nombre = "Ana", ID = 2, SalarioBase = 4000, LenguajePrincipal = "C#" };
        Contador c = new Contador { Nombre = "Luis", ID = 3, SalarioBase = 3500, HorasExtras = 50, PagoPorHoraExtra = 20 };

        g.MostrarInformacion();
        Console.WriteLine($"Salario Anual: {g.CalcularSalarioAnual()}");

        d.MostrarInformacion();
        Console.WriteLine($"Salario Anual: {d.CalcularSalarioAnual()}");

        c.MostrarInformacion();
        Console.WriteLine($"Salario Anual: {c.CalcularSalarioAnual()}");
    }
}
