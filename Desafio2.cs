using UnityEngine;

public class Desafio2 : MonoBehaviour
{
    public int numero_1;
    public int numero_2;
    public int numero_3;


    void Start()
    {
        int numero_maior = numero_1;

        if(numero_2 > numero_maior)
        {
            numero_maior = numero_2;
        }
        if(numero_3 > numero_maior)
        {
            numero_maior = numero_3;
        }

        Debug.Log("O maior número é: " + numero_maior);
    }
}
