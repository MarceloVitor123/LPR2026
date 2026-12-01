using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio2
{
    class Funcionario
    {
        public double salario;
        public string nome;

        public (string nome, double salario) dados() //para colocar string e double na mesma classe
        {
            return (nome, salario);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Funcionario x = new Funcionario(); x.nome = "José"; x.salario = 3001.00;

            (string n, double s) = x.dados(); //n está pegando o nome na classe dados, que no caso é José
            Console.WriteLine($"O nome do funcionário é: {n}"); //retorna o nome do José
            Console.WriteLine($"O salário do funcionário é: {s}"); //retorna o salário do José

            if(s < 2001)
            {
                s = s * 0.10;
            }
            else if(s < 3000)
            {
                s = s * 0.15;
            }
            else
            {
                s = s * 0.20;
            }
            
            Console.WriteLine($"O novo salário é: {s}");
        }
    }
}
