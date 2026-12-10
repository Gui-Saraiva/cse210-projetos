public class Natacao : Atividade
{
    private double _voltas;
    public Natacao(DateTime data, double minutos, double voltas) : base(data, minutos)
    {
        _voltas = voltas;
    }

    public double GetterObterVoltas()
    {
        return _voltas;
    }

    public override double ObterDistancia()
    {
        double distancia = GetterObterVoltas() * 50 / 1000;
        return distancia;
    }

    public override double ObterVelocidade()
    {
        double velocidade = ObterDistancia() / GetterObterMinutos() * 60;
        return velocidade;
    }

    public override double ObterRitmo()
    {
        double ritmo = 60 / ObterVelocidade();
        return ritmo;
    }
}