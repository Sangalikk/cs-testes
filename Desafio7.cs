using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class Desafio7 : MonoBehaviour
{
    int money = 0; 
    int multiplicador = 1; 

    public Text contador; 
    public void Click()
    {
        money+= multiplicador; 
        contador.text = money.ToString(); 
    }
    public void CliqueUpgrade(int preco)
    {
        if (preco <= money)
        {
            money -= preco;
            contador.text = money.ToString(); 
            multiplicador = multiplicador + (preco/10);
            Debug.Log("Upgrade concluido: " + preco/10 + " a cada clique");
        }
        else {
            Debug.Log("Não tem recursos...");
        }
    }
}
