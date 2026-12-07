using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRSimpleInteractable))]
public class MaquinaKebab : MonoBehaviour
{
    enum Estado { Vacia, Cortando, Lista }

    [Header("Cortar la carne")]
    [SerializeField] float tiempoCortado = 5f;
    [SerializeField] float distanciaMaxima = 4f;

    [Header("Panel con el tiempo")]
    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text texto;

    [Header("Debug (solo lectura)")]
    [SerializeField] Estado estado = Estado.Vacia;
    [SerializeField] float tiempo;

    XRSimpleInteractable interactable;
    Collider col;
    XRBaseInputInteractor mano;

    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        col = GetComponent<Collider>();
        panel.SetActive(false);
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

    void OnHoverEntered(HoverEnterEventArgs args)
    {
        mano = args.interactorObject as XRBaseInputInteractor;
        MostrarCartel();
    }

    void OnHoverExited(HoverExitEventArgs args)
    {
        mano = null;
        AvisoInteractuar.instancia.Ocultar();
    }

    void Update()
    {
        if (estado == Estado.Cortando)
        {
            tiempo -= Time.deltaTime;
            texto.text = "Cortando la carne... " + Mathf.CeilToInt(tiempo) + " s";

            if (tiempo <= 0)
            {
                estado = Estado.Lista;
                texto.text = "¡Carne lista!\nPulsa el gatillo para recoger";
            }
        }

        if (mano != null && EstaCerca() && mano.activateInput.ReadWasPerformedThisFrame())
        {
            Usar();
        }
    }

    public void Usar()
    {
        if (estado == Estado.Vacia)
        {
            estado = Estado.Cortando;
            tiempo = tiempoCortado;
            panel.SetActive(true);
            AvisoInteractuar.instancia.Ocultar();
        }
        else if (estado == Estado.Lista)
        {
            Inventario.instancia.AnadirKebab();
            estado = Estado.Vacia;
            panel.SetActive(false);
            MostrarCartel();
        }
    }

    public void MostrarCartel()
    {
        if (estado != Estado.Vacia) return;

        Vector3 arriba = col.bounds.center + Vector3.up * col.bounds.extents.y;
        AvisoInteractuar.instancia.Mostrar(arriba, "Pulsa el gatillo para cortar carne");
    }

    bool EstaCerca()
    {
        return Vector3.Distance(Camera.main.transform.position, transform.position) <= distanciaMaxima;
    }

    void LateUpdate()
    {
        if (panel.activeSelf)
        {
            Vector3 direccion = panel.transform.position - Camera.main.transform.position;
            direccion.y = 0;
            panel.transform.rotation = Quaternion.LookRotation(direccion);
        }
    }
}
