using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PROVA._10._03
{
    public abstract class Funcionario
    {
        public string? Nome { get; set; }
        public string? CPF { get; set; }
        public int Registro { get; set; }
        public float Salario { get; set; }

        public void baterPonto()
        {

        }
        public void receberPagamento()
        {

        }
        public abstract void calcularBonificação();

    }
}