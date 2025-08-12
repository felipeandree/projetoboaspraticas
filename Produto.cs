public class Produto
{
    private static int _ultimoId = 0;

    public int Id { get; private set; }
    public string Nome { get; private set; }
    public decimal Preco { get; private set; }

    private Produto(string nome, decimal preco)
    {
        Id = ++_ultimoId;
        Nome = nome;
        Preco = preco;
    }

    public static Produto Criar(string nome, decimal preco)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome do produto não pode ser vazio.", nameof(nome));
        }
        if (preco < 0)
        {
            throw new ArgumentException("O preço do produto não pode ser negativo.", nameof(preco));
        }

        return new Produto(nome, preco);
    }

    public override string ToString()
    {
        return $"Produto: {Id} - Nome: {Nome} - Preço: R${Preco:F2}";
    }
}
