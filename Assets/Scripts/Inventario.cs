
using System.Collections.Generic;
using UnityEngine;

public class Inventario : MonoBehaviour
{
    public static Inventario instancia;

    //Inspector
    [SerializeField] int patatasCocinadas;
    [SerializeField] int kebabs;
    [SerializeField] List<string> ingredientes = new List<string>();

    public int PatatasCocinadas => patatasCocinadas;
    public int Kebabs => kebabs;
    public List<string> Ingredientes => ingredientes;

    void Awake()
    {
        instancia = this;
    }

    public void AnadirPatataCocinada()
    {
        patatasCocinadas++;
        Debug.Log("Inventario: patatas cocinadas = " + patatasCocinadas);
    }

    public void AnadirKebab()
    {
        kebabs++;
        Debug.Log("Inventario: kebabs = " + kebabs);
    }

    public void CambiarIngrediente(string ingrediente)
    {
        if (ingredientes.Contains(ingrediente)) ingredientes.Remove(ingrediente);
        else ingredientes.Add(ingrediente);
        Debug.Log("Inventario: ingredientes = " + TextoIngredientes());
    }

    public void Entregar(bool conPatatas)
    {
        kebabs--;
        ingredientes.Clear();
        if (conPatatas) patatasCocinadas--;
    }

    public string TextoIngredientes()
    {
        if (ingredientes.Count == 0) return "ninguno";
        return string.Join(", ", ingredientes);
    }
}
