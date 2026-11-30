using System;

class Program
{
    static void Main(string[] args)
    {
        Tarefa tarefa = new Tarefa("Guilherme", "Multiplicação"); 
        Console.WriteLine(tarefa.ObterResumo());
        Console.WriteLine("");

        TarefaDeMatematica tarefaDeMatematica = new TarefaDeMatematica("Lucas", "Divisão", "7.3", "8-19");        
        Console.WriteLine(tarefaDeMatematica.ObterResumo());
        Console.WriteLine(tarefaDeMatematica.ObterListaDeTarefas());
        Console.WriteLine("");

        TarefaDeRedacao tarefaRedacao = new TarefaDeRedacao("Maria Antunes", "História da Europa", "As Causas da Segunda Guerra Mundial");
        Console.WriteLine(tarefaRedacao.ObterResumo());
        Console.WriteLine(tarefaRedacao.ObterInformacaoDaRedacao());
    }
}