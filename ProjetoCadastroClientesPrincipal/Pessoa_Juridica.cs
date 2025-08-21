namespace Cadastro;

public class Juridica : Clientes
{
    public string cnpj { get; set; }
    public string inscricao_estadual { get; set; }

    public virtual void CalcularImposto(float v)
    {
        this.valor_da_compra = v;
        this.valor_do_imposto = this.valor_da_compra * 20 / 100;
        this.valor_total = this.valor_do_imposto + this.valor_da_compra;
    }

    public override decimal CalcularImposto()
    {
        throw new NotImplementedException();
    }
}