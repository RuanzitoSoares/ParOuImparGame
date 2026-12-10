/*AUTORES..: Raul e Ruan
  DATA.....: 12/26
  OBJETIVO.: Criar um game test de par ou impar contra CPU, para aprender a desenvolver games*/

//FERRAMENTAS UTILIZADAS
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

public class ParOuImpar : MonoBehaviour //SCRIPT PRINCIPAL DA CLASSE DO PAR OU IMPAR
{
    //VARIAVEIS DE UI
    public InputField nome, num;
    public Dropdown escolha_jogador;
    public Text num_cpu, resultado;

    public void JogoParOuImpar() //SCRIPT QUE INICIA O GAME AO CLICAR NO BOTAO CENTRAL
    {
        if (string.IsNullOrWhiteSpace(nome.text) && string.IsNullOrWhiteSpace(num.text)) //VERIFICA SE O NOME E O NUMERO FORAM ESCRITOS COM ALGUM CARACTERE
        {
            resultado.text = "Digite seu nome e o número!";
            return;
        }

        int escolha_cpu = Random.Range(1, 7), result; //VARIAVEIS

        num_cpu.text = escolha_cpu.ToString(); //PASSANDO O NUMERO DA CPU PARA O TEXTO QUE IRA APARECER NA TELA

        result = (int.Parse(num.text) + escolha_cpu); //CALCULO DE VARIAVEIS E COM UI TAMBEM

        if (result % 2 != 0 && escolha_jogador.value == 0 && !string.IsNullOrWhiteSpace(nome.text)) //SE O RESULTADO FOR IMPAR E A ESCOLHA DO JOGADOR FOR A MESMA, ELE GANHA
        {
            resultado.text = "O número do(a) " + nome.text + " foi " + num.text + ", o numero da CPU foi " + num_cpu.text + ". A soma dos dois numeros da " + result + " e este numero e ímpar. Vitória do(a) " + nome.text + "!";
        }
        else if (result % 2 == 0 && escolha_jogador.value == 1 && !string.IsNullOrWhiteSpace(nome.text)) //SE O RESULTADO FOR PAR E A ESCOLHA DO JOGADOR FOR A MESMA, ELE GANHA
        {
            resultado.text = "O número do(a) " + nome.text + " foi " + num.text + ", o numero da CPU foi " + num_cpu.text + ". A soma dos dois numeros da " + result + " e este numero e par. Vitória do(a) " + nome.text + "!";
        }
        else if (result % 2 != 0 && escolha_jogador.value == 1 && !string.IsNullOrWhiteSpace(nome.text)) //SE O RESULTADO FOR IMPAR E A ESCOLHA DO JOGADOR FOR DIFERENTE, ELE PERDE
        {
            resultado.text = "O número do(a) " + nome.text + " foi " + num.text + ", o numero da CPU foi " + num_cpu.text + ". A soma dos dois numeros da " + result + " e este numero e ímpar. Vitória da CPU!";
        }
        else if (result % 2 == 0 && escolha_jogador.value == 0 && !string.IsNullOrWhiteSpace(nome.text)) //SE O RESULTADO FOR PAR E A ESCOLHA DO JOGADOR FOR DIFERENTE, ELE PERDE
        {
            resultado.text = "O número do(a) " + nome.text + " foi " + num.text + ", o numero da CPU foi " + num_cpu.text + ". A soma dos dois numeros da " + result + " e este numero e par. Vitória da CPU!";
        }
    }
}