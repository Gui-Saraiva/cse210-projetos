public class AtividadeDeReflexao : Atividade
{
    private List<string> _reflexoes = new List<string>();
    private List<string> _perguntas = new List<string>();

    public AtividadeDeReflexao() : base("'Reflexão'", "Esta atividade vai ajudar você a refletir sobre momentos da sua vida em que demonstrou força e resiliência. Isso vai ajudar a reconhecer o poder que possui e como pode usá-lo em outros aspectos da sua vida.")
    {

    }

    public void AdicionarReflexoes()
    {
        _reflexoes.Add("Pense em uma ocasião em que você defendeu outra pessoa.");
        _reflexoes.Add("Pense em uma ocasião em que você fez algo realmente difícil.");
        _reflexoes.Add("Pense em uma ocasião em que você ajudou alguém necessitado.");
        _reflexoes.Add("Pense em uma ocasião em que você fez algo verdadeiramente altruísta.");
    }

    public void AdicionarPerguntas()
    {    
        _perguntas.Add("Por que essa experiência foi significativa para você? ");
        _perguntas.Add("Você já fez algo assim antes? ");
        _perguntas.Add("Como você começou? ");
        _perguntas.Add("Como você se sentiu quando terminou? ");
        _perguntas.Add("O que tornou esse momento diferente de outras vezes em que você não teve tanto sucesso? ");
        _perguntas.Add("Qual é a sua coisa favorita sobre essa experiência? ");
        _perguntas.Add("O que você pode aprender com essa experiência que se aplica a outras situações? ");
        _perguntas.Add("O que você aprendeu sobre si mesmo por meio dessa experiência? ");
        _perguntas.Add("Como você pode manter essa experiência em mente no futuro? ");
    }

    public void Executar()
    {
        ExibirMensagemInicial();        
        AdicionarReflexoes(); // coloca todas as frases na lista de reflexoes
        AdicionarPerguntas(); // coloca todas as frases na lista de perguntas
        Random aleatorio = new Random();
        int indiceReflexoes = aleatorio.Next(_reflexoes.Count);
        string reflexao = _reflexoes[indiceReflexoes];        

        Console.WriteLine("Prepare-se...");

        ExibirProgresso();

        Console.WriteLine("");
        Console.WriteLine("Reflita sobre a seguinte frase:"); 
        Console.WriteLine("");       
        Console.WriteLine($"--- {reflexao} ---");
        Console.WriteLine("");
        Console.WriteLine("Quando tiver algo em mente, pressione ENTER para continuar.");
        Console.ReadLine();             
        Console.WriteLine("Agora reflita sobre cada uma das perguntas a seguir em relação a essa experiência.");            
        Console.Write("Você pode começar em: ");            
        ContagemRegressiva(6);
        Console.Clear();
        FazerPerguntas();
        ExibirMensagemFinal();
    }

    public void FazerPerguntas()
    {   
        _contagem = _duracao;
        Random aleatorio = new Random();
        while (_contagem > 0)
        {
            int indicePerguntas = aleatorio.Next(_perguntas.Count);
            string perguntas = _perguntas[indicePerguntas];
            Console.Write(perguntas);
            ExibirProgresso();
            ExibirProgresso();
            Console.WriteLine("");
            Console.WriteLine("");
            _contagem -= 8;            
        }
    }

        public void ContagemRegressiva(int segundos)
        {           
            for (int i = segundos; i > 0; i--)
            {
                Console.Write(i);
                Thread.Sleep(1000);
                Console.Write("\b \b");
                _contagem -= 1;
            }
        }
}