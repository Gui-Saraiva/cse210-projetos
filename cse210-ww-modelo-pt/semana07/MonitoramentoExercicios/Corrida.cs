public class Corrida : Atividade
{
    private double _distancia;      

    public Corrida (DateTime data, double duracao, double distancia) : base (data, duracao) // o construtor passa os valores das variaveis na instanciação do mesmo.
    {
        _distancia = distancia;
    }

    public double GetterDistancia()
    {
        return _distancia;
    }

    public override double ObterDistancia()
    {
        return GetterDistancia(); // passa o valor de distancia recebido pelo metodo getter
    }

    public override double ObterVelocidade()
    {
        double velocidade = (ObterDistancia() / GetterObterMinutos()) * 60;
        return velocidade;
    }

    public override double ObterRitmo()
    {
        double ritmo = GetterObterMinutos() / ObterDistancia();
        return ritmo;
    }
}