using System;



public class Adaptador : IProcessarCartao
{
    public BancoLegado oBanco = new BancoLegado();
    public void ProcessarCartao(decimal valor, string cliente)
    {
        oBanco.ProcessarCartao(valor, cliente);
    }
}