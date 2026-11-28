using System.Collections.Generic;

public class Cliente
{
    private string _nomeCliente = "";
    private Endereco _enderecoCliente;

    public Cliente(string nomeCliente, Endereco enderecoCliente)
    {
        _nomeCliente = nomeCliente;
        _enderecoCliente = enderecoCliente;
    }

    // metodos getter
    public string ObterNomeCliente()
    {
        return _nomeCliente;
    }

    public Endereco ObterEnderecoCliente()
    {
        return _enderecoCliente;
    }

    // metodo
    public bool VerificarPaisCliente()
    {
        return _enderecoCliente.VerificarPaisEndereco();
    }
}