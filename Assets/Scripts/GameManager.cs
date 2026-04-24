using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    [SerializeField] int longitud = 5;
    bool isGuessing = false;
    List<int> secuence;

    void Update()
    {
        if (!isGuessing)
        {
            secuence = GetOrder(longitud);
            longitud ++;
        }
    }

    public List<int> GetOrder(int length)
    {
        List<int> secuencia = new List<int>();
        isGuessing = true;

        for (int i = 0; i < length; i++)
        {
            int valorRandom = Random.Range(0, 4);
            secuencia.Add(valorRandom);
        }

        return secuencia;
    }

}




