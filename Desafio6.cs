using UnityEngine;

public class Desafio6 : MonoBehaviour
{
    public int x;
    public int y;
    public int z;

    void Start()
    {
        Debug.Log(MaiorQueMil(x, y, z)); 

    }
    bool MaiorQueMil(int x, int y, int z)
    {
        int calculo = (x+y)*z; 

        if(calculo > 1000)
        {
            return true;
        }
        else
        {
            return false; 
        }
    }
}
