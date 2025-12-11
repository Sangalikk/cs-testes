using UnityEngine;

public class Desafio3 : MonoBehaviour
{
    public string letra; 
    void Start()
    {
        if(letra == "A" || letra == "E" || letra == "I" || letra == "O" || letra == "U")
        {
            Debug.Log(letra + " é uma vogal");
        }
        else
        {
            Debug.Log(letra + " é uma consoante");
        }
    }

}
