using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instancia;

    [Header("Turno")]
    [SerializeField] CustomerBehaviour spawner;
    [SerializeField] int clientesPorTurno = 5;
    [SerializeField] float esperaEntreClientes = 3f;

    [Header("Clientes")]
    [SerializeField] float probabilidadAlien = 0.25f;
    [SerializeField] float probabilidadCamuflado = 0.25f;

    [Header("Dinero")]
    [SerializeField] int pagoPedido = 10;
    [SerializeField] int premioAlien = 20;
    [SerializeField] int multa = 15;

    [Header("Marcador")]
    [SerializeField] TMP_Text marcador;

    [Header("Debug (solo lectura)")]
    [SerializeField] int dinero;
    [SerializeField] int atendidos;
    [SerializeField] int aliensPillados;
    [SerializeField] int aliensColados;
    [SerializeField] int humanosDenunciados;

    void Awake()
    {
        instancia = this;
    }

    void Start()
    {
        ActualizarMarcador();
        spawner.SpawnearCliente();
    }

    public TipoCliente ElegirTipo()
    {
        float numero = Random.value;
        if (numero < probabilidadAlien) return TipoCliente.Alien;
        if (numero < probabilidadAlien + probabilidadCamuflado) return TipoCliente.AlienCamuflado;
        return TipoCliente.Humano;
    }

    public void ClienteTerminado(TipoCliente tipo, bool denunciado)
    {
        bool esAlien = tipo != TipoCliente.Humano;

        if (esAlien && denunciado)
        {
            dinero += premioAlien;
            aliensPillados++;
        }
        else if (esAlien && !denunciado)
        {
            dinero -= multa;
            aliensColados++;
        }
        else if (!esAlien && denunciado)
        {
            dinero -= multa;
            humanosDenunciados++;
        }
        else
        {
            dinero += pagoPedido;
        }

        atendidos++;

        if (atendidos < clientesPorTurno)
        {
            ActualizarMarcador();
            Invoke("SiguienteCliente", esperaEntreClientes);
        }
        else
        {
            FinDelTurno();
        }
    }

    void SiguienteCliente()
    {
        spawner.SpawnearCliente();
    }

    void ActualizarMarcador()
    {
        marcador.text = "Cliente " + (atendidos + 1) + "/" + clientesPorTurno
                      + "\nDinero: " + dinero + " €"
                      + "\nAliens pillados: " + aliensPillados;
    }

    void FinDelTurno()
    {
        marcador.text = "FIN DEL TURNO"
                      + "\nDinero: " + dinero + " €"
                      + "\nAliens pillados: " + aliensPillados
                      + "\nAliens colados: " + aliensColados
                      + "\nHumanos denunciados: " + humanosDenunciados;
    }
}
