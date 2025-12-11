using UnityEngine;

public class Desafio4 : MonoBehaviour
{
    public int lado1;
    public int lado2; 
    public int lado3; 

    void Start()
    {
        if(lado1 == lado2 && lado2 == lado3 && lado3 == lado1)
        {
            Debug.Log("Seu triângulo é equilátero");
        }else if(lado1 == lado2 || lado2 == lado3 || lado1 == lado3)
        {
            Debug.Log("Seu triângulo é isósceles");
        }
        else
        {
            Debug.Log("Seu triângulo é escaleno"); 
        }
    }

}
