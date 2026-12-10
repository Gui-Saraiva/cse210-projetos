public class Ciclismo : Atividade
{   
    private double _velocidade;
    public Ciclismo (DateTime data, double minutos, double velocidade) : base (data, minutos)
    {
        _velocidade = velocidade;
    }

    public double GetterObterVelocidade()
    {
        return _velocidade;
    }

    public override double ObterDistancia()
    {
        double distancia = GetterObterVelocidade() * GetterObterMinutos() / 60;
        return distancia;
    }

    public override double ObterVelocidade()
    {
        return GetterObterVelocidade();
    }

    public override double ObterRitmo()
    {
        double ritmo = 60 / GetterObterVelocidade();
        return ritmo;
    }
}