namespace Cadastro;

public class Fisica : Clientes
{
    public float cpf { get; set; }
    public string rg { get; set; }

    public virtual void CalcularImposto(float v)
    {
        this.valor_da_compra = v;
        this.valor_do_imposto = this.valor_da_compra * 10 / 100;
        this.valor_total = this.valor_do_imposto + this.valor_da_compra;

    }

    public override decimal CalcularImposto()
    {
        throw new NotImplementedException();
    }
}