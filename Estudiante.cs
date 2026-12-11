class Estudiante : Boleto
    {
        public Estudiante(int numero) : base(numero, 100)
        {
        }
        public override void imprimir()
        {
            Console.WriteLine("Numero de boleto: " + numero);
            Console.WriteLine("Tipo de boleto: Estudiante");
            Console.WriteLine("Precio: $ " + Precio);
        }
    }
