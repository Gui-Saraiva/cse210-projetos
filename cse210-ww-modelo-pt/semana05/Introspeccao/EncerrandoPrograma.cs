public class EncerrandoPrograma
{
    public void ContagemEncerramento()
    {   
        Console.Write("Encerrando programa em ");
        for (int i = 4; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");            
        }
        Console.WriteLine("");
        Console.WriteLine("Até a próxima. Não deixe de praticar!");
    }
}