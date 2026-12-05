public class AtividadeDeListagem : Atividade
{
    private List<string> _perguntas = new List<string>();
    private List<string> _usuario = new List<string>();

    public AtividadeDeListagem() : base("'Listagem'", "Esta atividade vai ajudar você a refletir sobre as coisas boas da sua vida, pedindo que você liste o máximo de coisas que puder em uma determinada área.")
    {

    }

    public void AdicionarPerguntasLista()
    {
        _perguntas.Add("Quem são as pessoas que você aprecia? ");
        _perguntas.Add("Quais são seus pontos fortes pessoais? ");
        _perguntas.Add("Quando você sentiu o Espírito Santo neste mês? ");
        _perguntas.Add("Quem são alguns dos seus heróis pessoais? ");
        _perguntas.Add("Quem são as pessoas que você ajudou esta semana? ");
    }

    public int ObterListaDoUsuario()
    {
        return _usuario.Count;
    }

    public void Executar()
    {
        ExibirMensagemInicial();
        _contagem = _duracao;
        AdicionarPerguntasLista();
        ObterPerguntaAleatoria();

        DateTime horaInicio = DateTime.Now;
        DateTime horafim = horaInicio.AddSeconds(_duracao);
        while (DateTime.Now < horafim)
        {
            Console.Write("> ");
            string itensUsuario = Console.ReadLine();
            _usuario.Add(itensUsuario);
        }
        Console.WriteLine($"Você listou {ObterListaDoUsuario()} itens!");
        Console.WriteLine("");
        ExibirMensagemFinal();
    }

    public void ObterPerguntaAleatoria()
    {
        Random aleatorio = new Random();
        int indicePerguntas = aleatorio.Next(_perguntas.Count);
        string pergunta = _perguntas[indicePerguntas];
        Console.WriteLine("Liste o máximo de respostas que conseguir para a seguinte pergunta: ");
        Console.WriteLine(pergunta);
        Console.Write("Você pode começar em: ");
        ExibirContagemRegressiva(6);
        Console.WriteLine("");
    }


}