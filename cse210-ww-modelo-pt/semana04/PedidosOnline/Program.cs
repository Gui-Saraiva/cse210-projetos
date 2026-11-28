using System;

class Program
{
    static void Main(string[] args)
    {
        // instanciando os objetos e passando os argumentos para as classes e seus construtores do cliente 1
        Endereco enderecoCliente1 = new Endereco("Dom Pedro I", "Boituva", "São Paulo", "Brasil");
        Cliente cliente1 = new Cliente("Guilherme", enderecoCliente1);
        Produto produtoCliente1 = new Produto("Playstation 5", "PS5", 2500m, 2);
        Produto produto2Cliente1 = new Produto("Arroz 5Kg", "ARZ", 15m, 5);
        Produto produto3Cliente1 = new Produto("Gravata", "GRV", 20m, 10);

        // instanciando os objetos e passando os argumentos para as classes e seus construtores do cliente 2
        Endereco enderecoCliente2 = new Endereco("Street General Osorio", "Brooklyn", "New York", "EUA");
        Cliente cliente2 = new Cliente("Angela", enderecoCliente2);
        Produto produtoCliente2 = new Produto("Perfume Boticario", "PFB", 190m, 2);
        Produto produto2Cliente2 = new Produto("Maquiagem", "MQG", 19m, 5);
        Produto produto3Cliente2 = new Produto("Vestido", "VES", 25m, 3);

        // adiciona os produtos do cliente 1 na lista
        List<Produto> produtosCliente1 = new List<Produto>();
        produtosCliente1.Add(produtoCliente1);
        produtosCliente1.Add(produto2Cliente1);
        produtosCliente1.Add(produto3Cliente1);

        // adiciona os produtos do cliente 2 na lista
        List<Produto> produtosCliente2 = new List<Produto>();
        produtosCliente2.Add(produtoCliente2);
        produtosCliente2.Add(produto2Cliente2);
        produtosCliente2.Add(produto3Cliente2);

        // passa os pedidos dos cliente para o construtor da classe Pedido
        Pedido pedidoCliente1 = new Pedido(cliente1, produtosCliente1);
        Pedido pedidoCliente2 = new Pedido(cliente2, produtosCliente2);

        Console.WriteLine($"{pedidoCliente1.ExibirEtiquetaEnvio()}\n{pedidoCliente1.ExibirEtiquetaEmbalagem()}");
        Console.WriteLine($"Produtos: {pedidoCliente1.CalcularTotalProdutos():C}");        
        Console.WriteLine($"Total com frete: {pedidoCliente1.CalcularCustoTotal():C}");
        Console.WriteLine("");
        Console.WriteLine($"{pedidoCliente2.ExibirEtiquetaEnvio()}\n{pedidoCliente2.ExibirEtiquetaEmbalagem()}");
        Console.WriteLine($"Produtos: {pedidoCliente2.CalcularTotalProdutos():C}");        
        Console.WriteLine($"Total com frete: {pedidoCliente2.CalcularCustoTotal():C}");
    }
}