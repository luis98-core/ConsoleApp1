class General : Boleto
{
    public General(int numero) : base(numero, 150)
    {
    }

    public override void imprimir()
    {
        Console.WriteLine("Numero de boleto: " + numero);
        Console.WriteLine("Tipo de boleto: General");
        Console.WriteLine("Precio: $ " + Precio);

    }

}