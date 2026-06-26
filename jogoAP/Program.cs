using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jogoAP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int oculto;
            int palpite;
            int li;
            int ls;
            int vez;
            int qtde;
            Random r = new Random();

            li = 1;
            ls = 100;
            vez = 1;

            oculto = r.Next(2, 100);

            do
            {
                Console.Write("Quantos jogadores? (2 até 5) ");
                qtde = int.Parse(Console.ReadLine());
            }
            while (qtde < 2 || qtde > 5);

            string[] nomes = new string[qtde + 1];
            int idx = 1;
            while (idx <= qtde)
            {
                Console.Write("Digite o nome do Jogador " + idx + ": ");
                nomes[idx] = Console.ReadLine();
                idx++;
            }

            bool jogoAtivo = true;

            do
            {
                int erros = 0;
                bool palpiteValido = false;
                bool jogadorExpulso = false;

                do
                {
                    Console.Write("{0}, digite número entre {1} e {2}: ", nomes[vez], li, ls);
                    palpite = int.Parse(Console.ReadLine());

                    if (palpite <= li || palpite >= ls)
                    {
                        erros++;
                        if (erros == 1)
                        {
                            Console.WriteLine("Palpite inválido. Verifique");
                        }
                        else if (erros == 2)
                        {
                            Console.WriteLine("Palpite continua inválido. Preste atenção no intervalo");
                        }
                        else
                        {
                            Console.WriteLine("Sem condição. Você não tem condição de continuar participando. Você perdeu!");
                            jogadorExpulso = true;
                            palpiteValido = true;
                            jogoAtivo = false;
                        }
                    }
                    else
                    {
                        palpiteValido = true;
                    }
                }
                while (!palpiteValido);

                if (!jogadorExpulso)
                {
                    if (palpite < oculto)
                    {
                        li = palpite;
                    }
                    else
                    {
                        if (palpite > oculto)
                        {
                            ls = palpite;
                        }
                        else
                        {
                            Console.WriteLine("Parabéns {0}, você perdeu!!!", nomes[vez]);
                            jogoAtivo = false;
                        }
                    }

                    vez++;
                    if (vez > qtde)
                    {
                        vez = 1;
                    }
                }
            }
            while (jogoAtivo);
        }
    }
}