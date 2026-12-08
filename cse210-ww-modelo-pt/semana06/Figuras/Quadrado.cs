public class Quadrado : Figura
{
    private int _lado;
    public Quadrado(string cor, int lado) : base(cor) // esse construtor recebe os parametros na instancia e passa o parametro cor para a base
    {
        _lado = lado;
    }

    public override double ObterArea()
    {
        return _lado * _lado;
    }
}