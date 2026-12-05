public class Atividade
{
    private string _nome;
    private string _descricao;
    protected int _duracao;
    protected int _contagem;

    public Atividade(string nome, string descricao)
    {
        _nome = nome;
        _descricao = descricao;
    }

    public void ExibirMensagemInicial()
    {
        Console.WriteLine($"Bem-Vindo(a) a atividade de {_nome}.");
        Console.WriteLine("");
        Console.WriteLine($"{_descricao}");
        Console.WriteLine("");
        Console.Write("Por quanto tempo, em segundos, você gostaria que sua sessão durasse? ");
        _duracao = int.Parse(Console.ReadLine());
        Console.Clear();
    }

    public void ExibirMensagemFinal()
    {   
        Console.WriteLine("Muito bem!!");
        ExibirProgresso();
        Console.WriteLine("");
        Console.WriteLine($"Você completou outros {_duracao} segundos na atividade de {_nome}");
        ExibirProgresso();
        Console.Clear();
    }

    public void ExibirProgresso()
    {   
        
        List<string> simbolos = new List<string>(); // crie um obj de lista string
        simbolos.Add("|");
        simbolos.Add("/");
        simbolos.Add("-");
        simbolos.Add("\\"); // duas barras pq uma barra é um comando reservado de escape, com duas o comando é anulado e imprime uma
        simbolos.Add("|");
        simbolos.Add("/");
        simbolos.Add("-");
        simbolos.Add("\\");

        foreach (string s in simbolos)
        {
            Console.Write(s);
            Thread.Sleep(500);
            Console.Write("\b \b");
        }
    }

    public void ExibirContagemRegressiva(int segundos)
    {           
        for (int i = segundos; i > 0 && _contagem > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
            _contagem -= 1;
        }
    }
      
}