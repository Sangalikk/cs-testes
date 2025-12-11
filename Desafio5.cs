using UnityEngine;

public class Desafio5 : MonoBehaviour
{
    public string jogador1;
    public string jogador2;

    public int jogada_jogador1;
    public int jogada_jogador2;

// O jogador preenche o checkbox se escolher par e deixa em branco se for impar
    public bool escolha_jogador1 = false;
    public bool escolha_jogador2 = false;


    void Start()
    {
        if(escolha_jogador1 == false && escolha_jogador2 == false)
        {
            Debug.Log("Por favor, preencha a checkbox aquele que escolher par");
            return; 
        }else if(escolha_jogador1 == true && escolha_jogador2 == true)
        {
            Debug.Log("Os dois jogadores não podem escolher par ao mesmo tempo");
            return;
        }

        int soma = jogada_jogador1 + jogada_jogador2;

        if(escolha_jogador1 == true)
        {
            if(soma % 2 == 0)
            {
                Debug.Log(soma + " é um número par, portanto, " + jogador1 + " venceu!");
            }
            else
            {
                Debug.Log(soma + " é um número impar, portanto, " + jogador2 + " venceu!"); 
            }
        }
        else
        {
            if(soma % 2 == 0)
            {
                Debug.Log(soma + " é um número par, portanto, " + jogador2 + " venceu!");
            }
            else
            {
                Debug.Log(soma + " é um número impar, portanto, " + jogador1 + " venceu!"); 
            }
        }
    }
}
