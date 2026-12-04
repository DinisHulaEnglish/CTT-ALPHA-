using System;

namespace ConsoleApp2
{
    class CTT
    {
        public string Morada;

        public string Tempo_de_entrega;

        public double Preco_do_Produto;

        public string Codigo_da_encomenda;

        public CTT(string Morada, string Tempo_de_entrega, double Preco_do_Produto, string Codigo_da_encomenda)
        {
            this.Morada = Morada;
            this.Tempo_de_entrega = Tempo_de_entrega;
            this.Preco_do_Produto = Preco_do_Produto;
            this.Codigo_da_encomenda = Codigo_da_encomenda;




        }

        public void Apresentar()
        {
            Console.WriteLine("A Morada é " +Morada+ "?");
            Console.WriteLine("O tempo estimado para a  entrega é de:" + Tempo_de_entrega);
            Console.WriteLine("O preço da sua entrega é de:" + Preco_do_Produto);
            Console.WriteLine("O Codigo da sua encomenda é:" + Codigo_da_encomenda);





        }
    }

    class program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Introduz a Morada");
            string Morada = Console.ReadLine();


            Console.WriteLine("Qual o tempo estimado de entrega ? (Introduz uma data mínima e uma data maxima)");
            string Tempo_de_entrega = Console.ReadLine();


            Console.WriteLine("Introduz o preço do produto");
            double preco_do_produto = Convert.ToDouble(Console.ReadLine());


            Console.WriteLine("Introduz o codigo da encomenda:");
            string codigo_da_encomenda  = Console.ReadLine();


        }


    }
}