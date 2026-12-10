public abstract class Atividade
{   
    private DateTime _data;
    private double _minutos;
    
    public Atividade(DateTime data, double minutos)
    {
        _data = data;
        _minutos = minutos;
    }

    // getter para o atributo privado
    public DateTime GetterObterData()
    {
        return _data;
    }

    // getter para o atributo privado
    public double GetterObterMinutos()
    {
        return _minutos;
    }

    public abstract double ObterDistancia();

    public abstract double ObterVelocidade();
        
    public abstract double ObterRitmo();

    public string ObterResumo()
    {   
        string resumo = $"{GetterObterData().ToString("dd/MM/yyyy")} {GetType().Name} ({GetterObterMinutos()}min): Distância {ObterDistancia():F1} km, Velocidade: {ObterVelocidade():F1} km/h, Ritmo: {ObterRitmo():F2} min por km";
        return resumo;
    }
}