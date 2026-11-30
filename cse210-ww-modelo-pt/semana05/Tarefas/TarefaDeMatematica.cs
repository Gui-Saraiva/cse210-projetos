public class TarefaDeMatematica : Tarefa // herda os valores da classe Tarefa
{
    private string _capitulo;
    private string _problemas;

    // construtor que recebe os parametros da classe base preenchendo os dois primeiros parametros (nomeEstudante e topico)
    public TarefaDeMatematica(string nomeEstudante, string topico, string capitulo, string problemas) : base(nomeEstudante, topico)
    {
        _capitulo = capitulo;
        _problemas = problemas;
    }

    public string ObterListaDeTarefas()
    {
        return $"Capítulo {_capitulo} Problemas {_problemas}";
    }
}