public abstract class Figura{
    private string _cor;

    public Figura(string cor) // esse construtor da classe base recebe a cor na instancia do objeto de cada classe derivada na main.
    {
        _cor = cor;
    }

    public string ObterCor() // metodo getter não tem parametro, retorna um valor
    {
        return _cor;
    }

    public void DefinirCor(string cor) // metodo setter sempre tem um parametro e não retorna nada
    {
        _cor = cor;
    }

    // metodo que pode ser substituido nas classes derivadas, como ele não tem um corpo não faz sentido criar um metodo "virtual".
    // por isso será uma função asbtrata que é vazia e deve ser preenchida por qualquer outra que herde a classe.
    // uma função abstrata nao tem chaves {} e faz com que a classe também seja abstrata.
    public abstract double ObterArea(); 
}