class Vip : Boleto
{
    public Vip(int numero) : base(numero, 300)
    {
    }
    public override void imprimir()
    {
        Console.WriteLine("Numero de boleto: " + numero);
        Console.WriteLine("Tipo de boleto: VIP");
        Console.WriteLine("Precio: $ " + Precio);
    }
}