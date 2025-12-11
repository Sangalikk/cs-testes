using UnityEngine;
using UnityEngine.UI;

public class Desafio8Final : MonoBehaviour
{
    public InputField nome;
    public Text nomePc; 
    public InputField numeroJogador;
    public InputField parOuImpar; 
    public Text numeroAleatorio;
    public Text resultado;
    int numeroRandom; 

    int Soma()
    {
        numeroRandom = Random.Range(0, 6);
        return numeroRandom + int.Parse(numeroJogador.text); 
    }
    public void Jogar()
    {
        if(parOuImpar.text != "par" || parOuImpar.text != "impar"){ resultado.text = "Só tem 2 opções, par ou impar";} 
        int calculo = Soma(); 
        if(parOuImpar.text == "par")
        {
            if(calculo % 2 == 0)
            {
                resultado.text = calculo + " é par, portanto " + nome.text + " é o vencedor!";
            }
            else
            {
                resultado.text = calculo + " é impar, portanto " + nomePc.text + " é o vencedor!";
            }
        }
        else
        {
            if(calculo % 2 == 0)
            {
                resultado.text = calculo + " é par, portanto " + nomePc.text + " é o vencedor!";
            }
            else
            {
                resultado.text = calculo + " é impar, portanto " + nome.text + " é o vencedor!";
            }
        }
        numeroAleatorio.text = numeroRandom.ToString(); 
    }
}
