using System.Collections.Generic;
public class Comentario
{
    private string _autorComentario = "";
    private string _comentario = "";

    // CONSTRUTOR, RECEBE OS VALORES DOS ATRIBUTOS E INICIALIZA O OBJETO DA CLASSE
    public Comentario(string autorComentario, string comentario)
    {
        _autorComentario = autorComentario; // passa o autor para o atributo privado
        _comentario = comentario; // passa o comentario para o atributo privado
    }

    // MÉTODOS
    public string ExibirAutor()
    {
        return _autorComentario;
    }

    public string ExibirComentario()
    {
        return _comentario;
    }
}

