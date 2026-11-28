using System.Collections.Generic;

public class Pedido
{
    private Cliente _cliente;
    private List<Produto> _produtos = new List<Produto>();

    public Pedido(Cliente cliente, List<Produto> produtos)
    {
        _cliente = cliente;
        _produtos = produtos;   
    }

    // getters
    public List<Produto> ObterListaProdutos()
    {
        return _produtos;
    }

    public Cliente ObterCliente()
    {
        return _cliente;
    }

    // metodos
    public decimal CalcularCustoTotal()
    {
        decimal valorTotal = 0m;
        foreach (Produto produto in _produtos)
        {
            valorTotal = produto.CalcularCustoProduto() + valorTotal;
        }
        return valorTotal + CalcularCustoEnvio();
    }

    public decimal CalcularCustoEnvio()
    {
        decimal custoEnvio = 0;
        if(_cliente.VerificarPaisCliente() == true)
        {
            custoEnvio = 5m;
        }
        else
        {
            custoEnvio = 35m;            
        }
        return custoEnvio;
    }

    public string ExibirEtiquetaEmbalagem()
    {
        string etiquetaProduto = "";
        foreach(Produto produto in _produtos)
        {
            etiquetaProduto += $"Produto: {produto.ObterNomeProduto()} - ID: {produto.ObterIdProduto()}\n";
        }
        return etiquetaProduto;
    }

    public string ExibirEtiquetaEnvio()
    {           
        string cliente = _cliente.ObterNomeCliente();
        string endereco = _cliente.ObterEnderecoCliente().ExibirEnderecoCompleto();
        string etiquetaEnvio = $"Cliente: {cliente}\nEndereço: {endereco}";

        return etiquetaEnvio;
    }

    public decimal CalcularTotalProdutos()
    {
        decimal valorTotal = 0m;
        foreach (Produto produto in _produtos)
        {
            valorTotal = produto.CalcularCustoProduto() + valorTotal;
        }
        return valorTotal;
    }
}