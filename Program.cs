public class Program
{

    public static decimal valor;
    public static string cliente;
    public static void AceitarCartao(IProcessarCartao iPCartao)
    {
        
        iPCartao.ProcessarCartao(valor, cliente);
    }
    public static void Main(string[] args)
    {
            Adaptador adaptador = new Adaptador();

            AceitarCartao(adaptador);   
    }
}