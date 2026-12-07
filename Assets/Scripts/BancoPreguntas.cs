using System.Collections.Generic;
using UnityEngine;

public enum TipoCliente { Humano, Alien, AlienCamuflado }

[System.Serializable]
public class Pregunta
{
    public string pregunta;
    public string respuestaHumano;
    public string respuestaAlien;
}

public class BancoPreguntas : MonoBehaviour
{
    public static BancoPreguntas instancia;

    public List<Pregunta> preguntas = new List<Pregunta>();
    public List<string> ingredientes = new List<string>();

    void Awake()
    {
        instancia = this;
    }

    public List<Pregunta> PreguntasAlAzar(int cuantas)
    {
        List<Pregunta> quedan = new List<Pregunta>(preguntas);
        List<Pregunta> elegidas = new List<Pregunta>();
        for (int i = 0; i < cuantas; i++)
        {
            int n = Random.Range(0, quedan.Count);
            elegidas.Add(quedan[n]);
            quedan.RemoveAt(n);
        }
        return elegidas;
    }

    public List<string> IngredientesAlAzar(int cuantos)
    {
        List<string> quedan = new List<string>(ingredientes);
        List<string> elegidos = new List<string>();
        for (int i = 0; i < cuantos; i++)
        {
            int n = Random.Range(0, quedan.Count);
            elegidos.Add(quedan[n]);
            quedan.RemoveAt(n);
        }
        return elegidos;
    }
}
