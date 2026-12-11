class Program
{
    static void Main(string[] args)
    {
        Boleto boleto1 = new General(1);
        Boleto boleto2 = new Vip(2);
        Boleto boleto3 = new Estudiante(3);

        Console.WriteLine("Venta De Boletos:");

        boleto1.imprimir();
        Console.WriteLine();
        boleto2.imprimir();
        Console.WriteLine();
        boleto3.imprimir();
    }
}