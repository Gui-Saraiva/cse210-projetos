using System.Collections.Generic;

public class GerenciadorVideos
{
    private List<Video> _video = new List<Video>(); // objeto da classe video em lista, dando acesso aos metodos publicos da classe video.

    public void AdicionarVideo(Video video)
    {
        _video.Add(video);
    }

    public void ExibirVideos()
    {
        foreach (Video video in _video) 
        {
            video.ExibirDados();
        }
    }
}