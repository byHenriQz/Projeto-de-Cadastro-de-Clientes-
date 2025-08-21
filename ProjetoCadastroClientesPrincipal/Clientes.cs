namespace Cadastro;

public abstract class Clientes
{
    public string nome { get; set; }
    public string endereco { get; set; }
    public float valor_da_compra { get; set; }
    public double valor_do_imposto { get; set; }
    public double valor_total { get; set; }


    public abstract decimal CalcularImposto();
  
}