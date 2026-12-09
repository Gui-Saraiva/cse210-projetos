public class MetaSimples : Meta
{
    private bool _estaConcluida; // retorna false por padrao quando nao atribui valor
    public MetaSimples(string nome, string descricao, string pontos) : base(nome, descricao, pontos)
    {

    }

    public override void RegistrarEvento()
    {
        _estaConcluida = true;
    }

    public override bool EstaConcluida()
    {
        return _estaConcluida; 
    }

    public override string ObterRepresentacaoEmTexto()
    {
        string marcacao = "[ ]";

        if (_estaConcluida == true)
        {
            marcacao = "[X]";
        }

        return $"{marcacao} {base.ObterRepresentacaoEmTexto()}";
    }

    public override string ObterDetalhesEmTexto()
    {
        return $"Simples | {base.ObterDetalhesEmTexto()} | {_estaConcluida}";
    }
}