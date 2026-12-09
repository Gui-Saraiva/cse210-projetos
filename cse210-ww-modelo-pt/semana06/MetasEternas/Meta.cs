public class Meta
{
    private string _nome;
    private string _descricao;
    private string _pontos;

    public Meta(string nome, string descricao, string pontos)
    {
        _nome = nome;
        _descricao = descricao;
        _pontos = pontos;
    }

    public virtual void RegistrarEvento()
    {

    }

    public virtual bool EstaConcluida()
    {
        return true;
    }

    public string ObterNome()
    {
        return _nome;
    }

    public string ObterPontos()
    {
        return _pontos;
    }

    public virtual int ObterBonus()
    {
        return 0;
    }

    public virtual string ObterRepresentacaoEmTexto()
    {           
        return $"{_nome} - {_descricao}";
    }

    public virtual string ObterDetalhesEmTexto()
    {
        return $"{_nome} | {_descricao} | {_pontos}";
    }
}