using System.IO; // para poder usar StreamWriter
public class GerenciadorDeMetas
{
    private List<Meta> _metas; // lista do tipo Meta da classe Meta, recebe todos os objetos dela e derivados a ela
    private int _pontos;
    public GerenciadorDeMetas()
    {
        _metas = new List<Meta>();
        _pontos = 0;
    }

    public void Iniciar()
    {
        string menu = "0";
        while (menu != "6")
        {
            ExibirInfoJogador();
            Console.WriteLine("");
            Console.WriteLine("Opções do Menu:");
            Console.WriteLine(" 1. Criar Nova Meta\n 2. Listar Metas\n 3. Salvar Metas\n 4. Carregar Metas\n 5. Registrar Evento\n 6. Sair");
            Console.Write("Selecione uma opção do menu: ");
            menu = Console.ReadLine();

            if (menu == "1") // criar nova meta. Simples, eterna ou de lista
            {
                CriarMeta();
            }
            else if (menu == "2")
            {
                ListarNomesDasMetas();
            }
            else if (menu == "3")
            {
                SalvarMetas();
            }
            else if (menu == "4")
            {
                CarregarMetas();
            }
            else if (menu == "5")
            {
                RegistrarEvento();
            }
            else if (menu == "6")
            {
                Console.WriteLine("Até a próxima!");
            }        
            else
            {
                Console.WriteLine("");
                Console.WriteLine("ERRO! Digite um número do menu.");
                Console.WriteLine("");
            }
        }
    }

    public void CriarMeta()
    {
        string criarMeta = "0";
        while (criarMeta != "4")
        {
            Console.WriteLine("");
            Console.WriteLine("Os tipos de metas são:");
            Console.WriteLine(" 1. Meta Simples");
            Console.WriteLine(" 2. Meta Eterna");
            Console.WriteLine(" 3. Meta de Lista de Tarefas");
            Console.WriteLine(" 4. Voltar");
            Console.Write("Qual tipo de meta você gostaria de criar? ");
            criarMeta = Console.ReadLine();

            if (criarMeta == "1") // criar meta simples
            {
                Console.Write("Qual é o nome da sua meta? ");
                string nome = Console.ReadLine();

                Console.Write("Qual é uma descrição abreviada da sua meta? ");
                string descricao = Console.ReadLine();

                Console.Write("Qual é a quantidade de pontos associada a esta meta? ");
                string pontos = Console.ReadLine();

                MetaSimples meta = new MetaSimples(nome, descricao, pontos);
                _metas.Add(meta);
                break;
            }
            else if (criarMeta == "2") // criar meta eterna
            {
                Console.Write("Qual é o nome da sua meta? ");
                string nome = Console.ReadLine();

                Console.Write("Qual é uma descrição abreviada da sua meta? ");
                string descricao = Console.ReadLine();

                Console.Write("Qual é a quantidade de pontos associada a esta meta? ");
                string pontos = Console.ReadLine();

                MetaEterna meta = new MetaEterna(nome, descricao, pontos);
                _metas.Add(meta);
                break;
            }
            else if (criarMeta == "3") // criar meta de lista
            {
                Console.Write("Qual é o nome da sua meta? ");
                string nome = Console.ReadLine();

                Console.Write("Qual é uma descrição abreviada da sua meta? ");
                string descricao = Console.ReadLine();

                Console.Write("Qual é a quantidade de pontos associada a esta meta? ");
                string pontos = Console.ReadLine();

                Console.Write("Quantas vezes essa meta precisa ser concluida para receber um bônus? ");
                int total = int.Parse(Console.ReadLine());

                Console.Write("Qual é o bônus por concluí-la esse número de vezes? ");
                int bonus = int.Parse(Console.ReadLine());

                MetaDeListaDeTarefas meta = new MetaDeListaDeTarefas(nome, descricao, pontos, total, bonus);
                _metas.Add(meta);
                break;
            }
            else if (criarMeta == "4") // voltar
            {
                Console.WriteLine("");
                break;
            }
            else
            {
                Console.WriteLine("");
                Console.WriteLine("ERRO! Digite um número do menu.");
            }

        }
    }

    public void ExibirInfoJogador()
    {
        Console.WriteLine($"Você tem {_pontos} pontos.");
    }

    public void ListarNomesDasMetas()
    {
        foreach (Meta m in _metas)
        {
            Console.WriteLine(m.ObterRepresentacaoEmTexto());
        }
    }

    public void RegistrarEvento()
    {
        int contador = 0;
        Console.WriteLine("As metas são:");

        foreach (Meta m in _metas)        
        {   
            contador ++;
            Console.WriteLine($"{contador}. {m.ObterNome()}");
        }
        
        Console.Write("Qual meta você concluiu? ");
        int registrar = int.Parse(Console.ReadLine()) - 1;        

        if (_metas[registrar].EstaConcluida() == false)
        {   
            int pontos = int.Parse(_metas[registrar].ObterPontos());
            _pontos = _pontos + pontos;
            _metas[registrar].RegistrarEvento(); // muda EstaConcluida para true nas sub classes menos na MetaEterna

            if (_metas[registrar].EstaConcluida() == true)
            {
            int bonus = _metas[registrar].ObterBonus();
            _pontos += bonus;
            }
        }
    }

    public void SalvarMetas()
    {   
        Console.Write("Qual o nome do arquivo? ");
        string nomeDoArquivo = Console.ReadLine();

        using (StreamWriter salvandoArquivo = new StreamWriter(nomeDoArquivo))
        {   
            salvandoArquivo.WriteLine($"Pontos | {_pontos}");

            foreach (Meta linha in _metas)
            {
                salvandoArquivo.WriteLine(linha.ObterDetalhesEmTexto());
            }            
        }
    }

    public void CarregarMetas()
    {   
        Console.Write("Qual o nome do arquivo? ");
        string nomeArquivo = Console.ReadLine();

        using (StreamReader lendoArquivo = new StreamReader(nomeArquivo))
        {   
            _metas.Clear(); // limpa todas as metas do arquivo txt antes de salvar as novas. Atualizando as metas.
            string[] pontos = lendoArquivo.ReadLine().Split('|'); // cria array e separa cada elemento pela | que já está na linha do texto nos métodos das subclasses
            int ponto = int.Parse(pontos[1]); // pega o elemento do indice 1 que é o numero
            _pontos = ponto; // recupera a pontuação em inteiro

            string linha = lendoArquivo.ReadLine(); // lê a linha das metas e guarda na variavel
            while (linha != null) // verifica se a linha tem texto ou se é null (vazia)
            {   
                string[] metas = linha.Split('|'); // se tem linha, faz separação dos dados em elementos de array, criando indices para os mesmos
                linha = lendoArquivo.ReadLine(); // le a proxima linha

                if(metas[0].Trim() == "Simples") // trim remove os espaços antes e depois dos textos para acertar o separador |
                {
                    MetaSimples metaSimples = new MetaSimples(metas[1], metas[2], metas[3]); // instancia a classe e passa os parametros do construtor

                    if(bool.Parse(metas[4]) == true)
                    {
                        metaSimples.RegistrarEvento(); // da instancia do obj acima chama o metodo que verifica se essa meta já foi concluida atribuindo true
                    }
                    _metas.Add(metaSimples);

                }
                else if (metas[0].Trim() == "Eterna")
                {
                    MetaEterna metaEterna = new MetaEterna(metas[1], metas[2], metas[3]);
                    _metas.Add(metaEterna);
                }
                else
                {
                    MetaDeListaDeTarefas metaListaTarefas = new MetaDeListaDeTarefas(metas[1], metas[2], metas[3], int.Parse(metas[5]), int.Parse(metas[6]));
                    
                    int concluidas = int.Parse(metas[4]);
                    for (int i = 0; i < concluidas; i++)
                    {
                        metaListaTarefas.RegistrarEvento();
                    }

                    _metas.Add(metaListaTarefas);
                }
            }
        }
    }
}