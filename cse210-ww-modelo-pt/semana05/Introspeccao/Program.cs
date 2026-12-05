using System;
// Para demonstrar criatividade Adicionei um classe EncerrandoPrograma para fazer uma contagem regressiva e se despedir do usuario ao escolher a opção 4 do menu.
// Fiz um tratamento com o else aqui na classe Program para aparecer uma msg de erro caso o usuário digite qualquer coisa que não seja os números do menu inicial.
class Program
{
    static void Main(string[] args)
    {
        
        string atividadeSelecionada = "-1";

        while (atividadeSelecionada != "4")
        {
            Console.WriteLine("Menu de Opções:\n 1. Iniciar a atividade de respiração\n 2. Iniciar a atividade de reflexão\n 3. Iniciar a atividade de listagem\n 4. Sair");
            Console.Write("Seleciona uma das opções do menu: ");
            atividadeSelecionada = Console.ReadLine();

            if (atividadeSelecionada == "1")
            {
                AtividadeDeRespiracao respiracao = new AtividadeDeRespiracao();
                Console.Clear();          
                respiracao.Executar();                              
            }
            else if (atividadeSelecionada == "2")
            {
                AtividadeDeReflexao reflexao = new AtividadeDeReflexao();
                Console.Clear();
                reflexao.Executar();
            }
            else if (atividadeSelecionada == "3")
            {
                AtividadeDeListagem lista = new AtividadeDeListagem();
                Console.Clear();
                lista.Executar();
            }
            else if (atividadeSelecionada == "4")
            {
                EncerrandoPrograma fim = new EncerrandoPrograma();
                fim.ContagemEncerramento();
            }
            else
            {
                Console.WriteLine("ERRO! Escolha uma opção válida.");
            }
        }        
    }
}