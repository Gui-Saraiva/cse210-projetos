using System;

class Program
{
    static void Main(string[] args)
    {
        Quadrado quadrado = new Quadrado("azul", 5);
        //Console.WriteLine(quadrado.ObterCor());
        //Console.WriteLine(quadrado.ObterArea());

        Retangulo retangulo = new Retangulo("verde", 2, 10);
        //Console.WriteLine(retangulo.ObterCor());
        //Console.WriteLine(retangulo.ObterArea());

        Circulo circulo = new Circulo("vermelha", 35);
        //Console.WriteLine(circulo.ObterCor());
        //Console.WriteLine(circulo.ObterArea());

        List<Figura> figuras = new List<Figura>(); // cria uma lista do tipo Figura (classe base), aceita qualquer obj Figura ou derivado de Figura
        figuras.Add(quadrado); // adiciona os objetos pelo nome da instancia de cada objeto
        figuras.Add(retangulo);
        figuras.Add(circulo);

        foreach(Figura fig in figuras)
        {   
            // todas as classes derivadas possuem cor e area
            string cor = fig.ObterCor();
            double area = fig.ObterArea();

            Console.WriteLine($"A forma {cor} tem uma area de {area}.");
        }
    }
}