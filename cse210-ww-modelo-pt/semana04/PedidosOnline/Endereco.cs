using System.Collections.Generic;

public class Endereco
{
    private string _rua = "";
    private string _cidade = "";
    private string _estado = "";
    private string _pais = "";

    // construtor que iniciliza os atributos membro privados da classe
    public Endereco(string rua, string cidade, string estado, string pais)
    {
        _rua = rua;
        _cidade = cidade;
        _estado = estado;
        _pais = pais;
    }

    // metodo getter
    public string ObterPais()
    {
        return _pais;
    }

    public bool VerificarPaisEndereco()
    {
        if(ObterPais() == "EUA")
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    // metodo
    public string ExibirEnderecoCompleto()
    {
        return ($"Rua: {_rua}\nCidade: {_cidade}\nEstado: {_estado}\nPaís: {_pais}");
    }

}