using System.Collections.Generic;
public class Produto
{   
    // atributos membros da classe privados. Somente métodos dessa classe podem acessá-los
    private string _nomeProduto = "";
    private string _idProduto = "";
    private decimal _precoUnitario = 0;
    private int _quantidadeProduto = 0;

    // construtor que define os valores dos atributos membro privados
    public Produto(string nomeProduto, string idProduto, decimal precoUnitario, int quantidadeProduto)
    {
        _nomeProduto = nomeProduto;
        _idProduto = idProduto;
        _precoUnitario = precoUnitario;
        _quantidadeProduto = quantidadeProduto;
    }

    // getters
    public string ObterNomeProduto()
    {
        return _nomeProduto;
    }

    public string ObterIdProduto()
    {
        return _idProduto;
    }

    // metodo
    public decimal CalcularCustoProduto()
    {
        decimal total = _precoUnitario * _quantidadeProduto;
        return total;
    }
}