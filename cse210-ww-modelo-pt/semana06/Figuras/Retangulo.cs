public class Retangulo : Figura
{
    double _largura;
    double _comprimento;
    public Retangulo(string cor, double largura, double comprimento) : base(cor)
    {
        _largura = largura;
        _comprimento = comprimento;
    }

    public override double ObterArea()
    {
        return _largura * _comprimento;
    }
}