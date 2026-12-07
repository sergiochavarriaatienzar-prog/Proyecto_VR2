// NPCSistema.cs
// Sistema de preguntas muy básico con un cliente (NPC).
// Al apuntarle sale el cartel; con el gatillo se habla con él, una frase cada vez.
// Va en el cliente (el que tiene el Collider), junto a su XR Simple Interactable.
using System.Collections;                               // IEnumerator (corrutinas)
using System.Collections.Generic;
using TMPro;                                            // TMP_Text
using UnityEngine;
using UnityEngine.Events;                               // UnityEvent
using UnityEngine.XR.Interaction.Toolkit;               // HoverEnterEventArgs, HoverExitEventArgs
using UnityEngine.XR.Interaction.Toolkit.Interactables; // XRSimpleInteractable
using UnityEngine.XR.Interaction.Toolkit.Interactors;   // XRBaseInputInteractor

[RequireComponent(typeof(XRSimpleInteractable))]
public class NPCSistema : MonoBehaviour
{
    [Header("Bocadillo encima de la cabeza")]
    [SerializeField] GameObject bocadillo;   // el Canvas del cliente (se enciende y se apaga)
    [SerializeField] TMP_Text texto;         // el Text (TMP) que hay dentro

    [Header("Conversación")]
    [SerializeField] string pregunta = "¿Qué desea?";
    [SerializeField] string entrega = "Toma.";
    [SerializeField] string gracias = "¡Gracias!";
    [SerializeField] string graciasAlien = "Gracias, humano. Je, je.";
    [SerializeField] string acusacion = "¡Tú eres un alien!";
    [SerializeField] int numeroPreguntas = 3;
    [SerializeField] float esperaEntreFrases = 1.5f; // segundos entre tu frase y la del cliente
    [SerializeField] float esperaAlFinal = 2f;       // segundos con el "¡Gracias!" antes de avisar

    // Se lanza al acabar la conversación. En el prefab se le arrastra
    // el método del cliente/spawner que hace que se vaya.
    public UnityEvent alTerminar;

    [Header("Cliente (solo lectura)")]
    [SerializeField] TipoCliente tipo;
    [SerializeField] List<string> pedido = new List<string>();
    [SerializeField] bool conPatatas;

    // En qué punto de la conversación estamos
    enum Paso { Preguntar, Interrogar, Entregar, Terminado }
    Paso paso = Paso.Preguntar;
    bool hablando;   // mientras salen las frases no se puede volver a pulsar
    bool denunciado;

    List<Pregunta> preguntas;
    int preguntasHechas;
    int preguntaQueLeDelata;

    XRSimpleInteractable interactable;
    Collider col;                 // para saber dónde está la parte de arriba del cliente
    XRBaseInputInteractor mano;   // la mano que me está apuntando (null si ninguna)

    public TipoCliente Tipo => tipo;

    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        col = GetComponentInChildren<Collider>();
        bocadillo.SetActive(false);   // al principio no dice nada
    }

    void Start()
    {
        tipo = GameManager.instancia.ElegirTipo();
        pedido = BancoPreguntas.instancia.IngredientesAlAzar(Random.Range(1, 4));
        conPatatas = Random.value < 0.5f;
        preguntas = BancoPreguntas.instancia.PreguntasAlAzar(numeroPreguntas);
        preguntaQueLeDelata = Random.Range(0, numeroPreguntas);
    }

    void OnEnable()
    {
        interactable.hoverEntered.AddListener(OnHoverEntered);
        interactable.hoverExited.AddListener(OnHoverExited);
    }

    void OnDisable()
    {
        interactable.hoverEntered.RemoveListener(OnHoverEntered);
        interactable.hoverExited.RemoveListener(OnHoverExited);
    }

    // Empiezo a apuntarle: me guardo la mano y saco el cartel
    void OnHoverEntered(HoverEnterEventArgs args)
    {
        mano = args.interactorObject as XRBaseInputInteractor;
        MostrarCartel();
    }

    // Dejo de apuntarle: olvido la mano y escondo el cartel
    void OnHoverExited(HoverExitEventArgs args)
    {
        mano = null;
        AvisoInteractuar.instancia.Ocultar();
    }

    void Update()
    {
        if (mano == null) return;

        if (mano.activateInput.ReadWasPerformedThisFrame())
        {
            Interactuar();
        }
        else if (mano.selectInput.ReadWasPerformedThisFrame())
        {
            Denunciar();
        }
    }

    public void Interactuar()
    {
        if (hablando || paso == Paso.Terminado) return;

        if (paso == Paso.Preguntar)
        {
            paso = Paso.Interrogar;
            StartCoroutine(Hablar(pregunta, TextoPedido()));
        }
        else if (paso == Paso.Interrogar)
        {
            Pregunta p = preguntas[preguntasHechas];
            string respuesta = p.respuestaHumano;
            if (tipo == TipoCliente.Alien) respuesta = p.respuestaAlien;
            if (tipo == TipoCliente.AlienCamuflado && preguntasHechas == preguntaQueLeDelata) respuesta = p.respuestaAlien;

            preguntasHechas++;
            if (preguntasHechas == preguntas.Count) paso = Paso.Entregar;
            StartCoroutine(Hablar(p.pregunta, respuesta));
        }
        else if (paso == Paso.Entregar)
        {
            if (PedidoCorrecto())
            {
                Inventario.instancia.Entregar(conPatatas);
                paso = Paso.Terminado;
                if (tipo == TipoCliente.Humano) StartCoroutine(Hablar(entrega, gracias));
                else StartCoroutine(Hablar(entrega, graciasAlien));
            }
            else
            {
                StartCoroutine(Hablar(entrega, "Esto no es lo que he pedido. " + TextoPedido()));
            }
        }
    }

    public void Denunciar()
    {
        if (hablando || paso == Paso.Preguntar || paso == Paso.Terminado) return;

        denunciado = true;
        paso = Paso.Terminado;
        if (tipo == TipoCliente.Humano) StartCoroutine(Hablar(acusacion, "¿Qué dices? Yo solo quería cenar..."));
        else StartCoroutine(Hablar(acusacion, "¡¿Cómo lo has sabido?!"));
    }

    string TextoPedido()
    {
        string frase = "Un kebab con " + string.Join(", ", pedido);
        if (conPatatas) frase += " y unas patatas";
        return frase + ", por favor.";
    }

    bool PedidoCorrecto()
    {
        Inventario inventario = Inventario.instancia;
        if (inventario.Kebabs == 0) return false;
        if (conPatatas && inventario.PatatasCocinadas == 0) return false;
        if (inventario.Ingredientes.Count != pedido.Count) return false;
        foreach (string ingrediente in pedido)
        {
            if (!inventario.Ingredientes.Contains(ingrediente)) return false;
        }
        return true;
    }

    // Corrutina: saca tu frase, espera unos segundos y saca la del cliente.
    // (yield return new WaitForSeconds = "espera aquí y sigue luego")
    IEnumerator Hablar(string fraseTuya, string fraseCliente)
    {
        hablando = true;
        AvisoInteractuar.instancia.Ocultar();   // mientras habla no sale el cartel

        bocadillo.SetActive(true);
        texto.text = "Tú: " + fraseTuya;
        yield return new WaitForSeconds(esperaEntreFrases);
        texto.text = "Cliente: " + fraseCliente;

        if (paso == Paso.Terminado)
        {
            yield return new WaitForSeconds(esperaAlFinal);
            bocadillo.SetActive(false);
            GameManager.instancia.ClienteTerminado(tipo, denunciado);
            alTerminar.Invoke();   // el spawner hace que se vaya
        }

        hablando = false;
        if (mano != null) MostrarCartel();   // si le sigues apuntando, vuelve el cartel
    }

    // El cartel cambia según lo que toca hacer (y no sale si ya ha terminado)
    public void MostrarCartel()
    {
        if (hablando || paso == Paso.Terminado) return;

        string mensaje = "Pulsa el gatillo para preguntar";
        if (paso == Paso.Interrogar) mensaje = "Pulsa el gatillo para preguntar\nAgarre: denunciar alien";
        if (paso == Paso.Entregar) mensaje = "Pulsa el gatillo para entregar\nAgarre: denunciar alien";

        Vector3 arriba = col.bounds.center + Vector3.up * col.bounds.extents.y;
        AvisoInteractuar.instancia.Mostrar(arriba, mensaje);
    }

    // Mientras se ve, el bocadillo mira siempre al jugador (igual que el cartel)
    void LateUpdate()
    {
        if (bocadillo.activeSelf)
        {
            Vector3 direccion = bocadillo.transform.position - Camera.main.transform.position;
            direccion.y = 0;
            bocadillo.transform.rotation = Quaternion.LookRotation(direccion);
        }
    }
}
