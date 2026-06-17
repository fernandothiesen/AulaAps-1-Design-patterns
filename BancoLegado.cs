using System; 


public class BancoLegado
{
    public virtual void ProcessarCartao(decimal valor, string cliente)
    {
        Console.WriteLine($"Transacao confirmada, valor = {valor = 100.0m},{cliente = "Fernando"}");
    }
}