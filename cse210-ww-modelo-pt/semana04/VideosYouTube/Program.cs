using System;

class Program
{
    static void Main(string[] args)
    {
        // Criação dos objetos do tipo Video da classe Video, eles tem acesso a classe e seus métodos públicos e passam os argumentos para o construtor da classe.
        Video video1 = new Video("Novo jogo RPG", "Gui", 300);
        Video video2 = new Video("Aprenda Pixel Art", "Pedro", 100);
        Video video3 = new Video("Crie suas próprias músicas de jogos", "Lana", 200);        

        // Criação dos obj do tipo Comentario, tem acesso aos metodos publicos da classe e passam os parametros para o construtor da mesma.
        Comentario comentario1Video1 = new Comentario("Jorge", "Excelente vídeo, ótima didática!");
        Comentario comentario2Video1 = new Comentario("Leandro", "Gostei muito, estou baixando o jogo agora.");
        Comentario comentario3Video1 = new Comentario("Mariana", "Amei o jogo, vai fazer muito sucesso!");

        Comentario comentario1Video2 = new Comentario("Ana", "excelente explicação.");
        Comentario comentario2Video2 = new Comentario("João", "melhor vídeo que já vi sobre pixel art.");
        Comentario comentario3Video2 = new Comentario("Raquel", "salvei nos favoritos e me inscrevi no canal");

        Comentario comentario1Video3 = new Comentario("Rafael", "Ótimo vídeo.");
        Comentario comentario2Video3 = new Comentario("Tiago", "Nunca foi tão fácil entender.");
        Comentario comentario3Video3 = new Comentario("Fernanda", "Obrigada pelo seu excelente trabalho.");

        // add os objs na lista da classe video
        video1.AdicionarComentario(comentario1Video1); 
        video1.AdicionarComentario(comentario2Video1); 
        video1.AdicionarComentario(comentario3Video1); 

        video2.AdicionarComentario(comentario1Video2);
        video2.AdicionarComentario(comentario2Video2);
        video2.AdicionarComentario(comentario3Video2);

        video3.AdicionarComentario(comentario1Video3);
        video3.AdicionarComentario(comentario2Video3);
        video3.AdicionarComentario(comentario3Video3);

        GerenciadorVideos gerenciador = new GerenciadorVideos();
        gerenciador.AdicionarVideo(video1);
        gerenciador.AdicionarVideo(video2);
        gerenciador.AdicionarVideo(video3);
        gerenciador.ExibirVideos();
    }
}