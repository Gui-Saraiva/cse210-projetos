public class MetaDeListaDeTarefas : Meta
{
    private int _concluidas = 0;
    private int _total;
    private int _bonus;
    public MetaDeListaDeTarefas(string nome, string descricao, string pontos, int total, int bonus) : base(nome, descricao, pontos)
    {
        _total = total;
        _bonus = bonus;
    }

    public override void RegistrarEvento()
    {
        if (_concluidas < _total)
        {
            _concluidas ++;
        }        
    }

    public override bool EstaConcluida()
    {
        if (_concluidas >= _total)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    
    public override string ObterRepresentacaoEmTexto()
    {   
        string marcacao = "[ ]";

        if (EstaConcluida())
        {
            marcacao = "[X]";
        }
        return $"{marcacao} {base.ObterRepresentacaoEmTexto()} -- Concluídas até agora: {_concluidas}/{_total}";
    }

    public override int ObterBonus()
    {
        return _bonus;
    }

    public override string ObterDetalhesEmTexto()
    {
        return $"Lista | {base.ObterDetalhesEmTexto()} | {_concluidas} | {_total} | {_bonus}";
    }
}