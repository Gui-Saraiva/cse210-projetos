using System.Collections.Generic;
public class Video
{
    private string _titulo = "";
    private string _autor = "";
    private int _duracaoVideo = 0;
    private List<Comentario> _comentario = new List<Comentario>(); // guarda os obj com autor e comentario do autor

    // CONSTRUTOR, RECEBE OS VALORES DOS ATRIBUTOS E INICIALIZA O OBJETO DA CLASSE
    public Video(string titulo, string autor, int duracaoVideo)
    {
        _titulo = titulo;
        _autor = autor;
        _duracaoVideo = duracaoVideo;
    }

    // MÉTODOS
    public string ObterTitulo()
    {
        return _titulo;
    }

    public string ObterAutor()
    {
        return _autor;
    }

    public int ObterDuracaoVideo()
    {
        return _duracaoVideo;
    }

    public void AdicionarComentario(Comentario comentario)
    {
        _comentario.Add(comentario);
    }

    public int ObterQuantidadeComentarios()
    {
        return _comentario.Count;
    }

    public void ExibirNumComentarios()
    {
        Console.WriteLine($"{ObterQuantidadeComentarios()} comentários");
    }

    public void ExibirComentarios()
    {
        foreach (Comentario coment in _comentario)
        {
            Console.WriteLine($"{coment.ExibirAutor()} disse: {coment.ExibirComentario()}");
        }
    }

    public void ExibirDados()
    {
        Console.WriteLine($"Título: {ObterTitulo()}. Autor: {ObterAutor()}. Tempo {ObterDuracaoVideo()} segundos.");
        ExibirNumComentarios();
        ExibirComentarios();
        Console.WriteLine("");
    }
}

