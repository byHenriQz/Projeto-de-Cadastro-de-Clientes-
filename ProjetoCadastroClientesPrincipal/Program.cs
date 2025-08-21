using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.IO;


namespace Cadastro;

public class Program
{
    public static void Main(string[] args)
    {
        List<string> registros = new List<string>(); //criar lista registros
        string opcao; // variável para armazenar a resposta do usuário sobre incluir mais registros

        // Estrutura de Repetição do e while 
        do
        {

            Console.WriteLine("Informe seu nome: ");
            string nome_var = Console.ReadLine();

            Console.WriteLine("Informe seu endereco:");
            string endereco_var = Console.ReadLine();

            // Padronizar a resposta para letra maiúscula, usando o ToUpper/ Nomralização de Dados.

            Console.WriteLine("Informe se você é Pessoa Física(F) ou Pessoa Juridica(J): ");
            string pessoa_var = Console.ReadLine().ToUpper();
           
            if (pessoa_var == "F")
            {
                Fisica pf = new Fisica();
                pf.nome = nome_var;
                pf.endereco = endereco_var;

                //Verificar se o CPF contem os caracteres corretos e remover os caracteres indesejados ou errados/ Sanitização de dados.

                try
                {
                    Console.WriteLine("Informe o cpf:");
                    float cpf_var = float.Parse(Console.ReadLine());
                    pf.cpf = cpf_var;
                 }
                catch (FormatException)
                {
                    Console.WriteLine("Erro: Entrada invalida, digite apenas números.");
                    Console.WriteLine("Informe o cpf novamente:");
                    float cpf_var = float.Parse(Console.ReadLine());
                    pf.cpf = cpf_var;
                }
                

                Console.WriteLine("Informe o rg: ");
                string rg_var = Console.ReadLine();
                pf.rg = rg_var;

                Console.WriteLine("Informe o valor da compra: ");
                float valor_var = float.Parse(Console.ReadLine());
                pf.CalcularImposto(valor_var);

                Console.WriteLine("Nome: " + pf.nome);
                Console.WriteLine("Endereço: " + pf.endereco);
                Console.WriteLine("CPF: " + pf.cpf);
                Console.WriteLine("RG: " + pf.rg);
                Console.WriteLine("Valor da compra: " + pf.valor_da_compra);
                Console.WriteLine("Valor do imposto: " + pf.valor_do_imposto);
                Console.WriteLine("Valor total: " + pf.valor_total);

                string registro = $"Pessoa Física- Nome:{pf.nome}, Endereço:{pf.endereco}, CPF:{pf.cpf}, RG:{pf.rg}, Valor da compra:{pf.valor_da_compra}, Valor do imposto:{pf.valor_do_imposto}, Valor total:{pf.valor_total}";
                registros.Add(registro);

            }

            if (pessoa_var == "J")
            {
                Juridica pj = new Juridica();
                pj.nome = nome_var;
                pj.endereco = endereco_var;

                Console.WriteLine("Informe o cnpj:");
                
                string cnpj_var = Console.ReadLine();
                pj.cnpj = cnpj_var;


                Console.WriteLine("inscricao_estadual:");
                string inscricao_estadual_var = Console.ReadLine();
                pj.inscricao_estadual = inscricao_estadual_var;

                // Verificar se o valor da compra é maior que 0/ Filtragem de dados.

                Console.WriteLine("Informe o valor da compra:");
                if (float.TryParse(Console.ReadLine(), out float valor_var) && valor_var > 0)
                {
                    Console.WriteLine($"Valor válido: {valor_var}");
                    pj.CalcularImposto(valor_var);
                }

                else
                {
                    Console.WriteLine("Erro: Digite um valor válido(numero positivo).");
                    valor_var = float.Parse(Console.ReadLine());
                }
                
         

                Console.WriteLine("Nome:" + pj.nome);
                Console.WriteLine("Endereço:" + pj.endereco);
                Console.WriteLine("Inscrição estadual:" + pj.inscricao_estadual);
                Console.WriteLine("Valor da compra: " + pj.valor_da_compra);
                Console.WriteLine("Valor do imposto: " + pj.valor_do_imposto);
                Console.WriteLine("Valor total: " + pj.valor_total);

                string registro = $"Pessoa Juridica- Nome:{pj.nome}, Endereço:{pj.endereco}, CNPJ:{pj.cnpj}, Inscrição estadual:{pj.inscricao_estadual}, Valor da compra:{pj.valor_da_compra}, Valor do imposto:{pj.valor_do_imposto}, Valor total:{pj.valor_total}";
                registros.Add(registro);
            }
           

            //Pergunta para saber se o usuario deseja fazer mais cadastros.


            Console.WriteLine("Deseja cadastrar outra pessoa? (s/n)");
            opcao = Console.ReadLine().ToLower();

        } while (opcao == "s");

        Console.WriteLine("Fim do programa!");
        

        File.AppendAllLines("registros.txt", registros);
        Console.WriteLine("Dados salvos em registros.txt");
    }
}