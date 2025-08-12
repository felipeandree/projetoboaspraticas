class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("produtos criados");

        var produto1 = Produto.Criar("Mouse Gamer", 150.00m);
        var produto2 = Produto.Criar("Teclado Mecânico", 350.00m);

        Console.WriteLine(produto1);
        Console.WriteLine(produto2);

        Console.ReadLine(); // pode rodar com dotnet run no terminal 
    }
}
