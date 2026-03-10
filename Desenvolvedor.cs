using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PROVA._10._03
{
    public class Desenvolvedor : Funcionario
    {

        public override void calcularBonificação()
        {
            Console.WriteLine("Calculando a Bonificação do dev ");
        }
    }
}