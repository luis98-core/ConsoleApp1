 abstract class  Boleto
{
    private int _numero;
    private double precio; 

    public int numero
    {
        get { return _numero; }
        set { _numero = value; }
    }
    public double Precio
    {
        get { return precio; }
        set { precio = value; }
    }
    public Boleto(int numero, double precio)
    {
        this._numero = numero;
        this.precio = precio;
    }
    public abstract void imprimir();
}
