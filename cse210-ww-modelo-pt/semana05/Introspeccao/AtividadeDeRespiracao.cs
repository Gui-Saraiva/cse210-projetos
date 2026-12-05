public class AtividadeDeRespiracao : Atividade
{
    public AtividadeDeRespiracao() : base("'Respiração'", "Esta atividade vai ajudar você a relaxar, guiando-o a inspirar e expirar lentamente. Esvazie sua mente e foque na sua respiração.")
    {

    }

    public void Executar()
    {           
        ExibirMensagemInicial();
        _contagem = _duracao;
        
        Console.Clear();
        Console.WriteLine("Prepare-se...");
        ExibirProgresso();
        Console.WriteLine("");
        Console.WriteLine("");
       
        while (_contagem > 0)
        {   
            Console.Write("Inspire... ");
            ExibirContagemRegressiva(4);            

            if (_contagem > 0)
            {
                Console.WriteLine("");
                Console.Write("Agora Expire... ");
                ExibirContagemRegressiva(6);
            }
            
            Console.WriteLine("");
            Console.WriteLine("");
        }        

        ExibirMensagemFinal();        
    }
}