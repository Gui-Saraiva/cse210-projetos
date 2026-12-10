using System;

class Program
{
    static void Main(string[] args)
    {
        List<Atividade> atividadesFisicas = new List<Atividade>();

        Corrida corrida = new Corrida(DateTime.Now, 30, 4.8); // passa os valores para o construtor da classe
        atividadesFisicas.Add(corrida);

        Ciclismo ciclismo = new Ciclismo(DateTime.Now, 30, 16.3);
        atividadesFisicas.Add(ciclismo);

        Natacao natacao = new Natacao(DateTime.Now, 30, 7);
        atividadesFisicas.Add(natacao);

        foreach (Atividade atividade in atividadesFisicas)
        {
            Console.WriteLine(atividade.ObterResumo()); // puxa da base Atividade o metodo que resume todas as subclasses
        }
    }
}