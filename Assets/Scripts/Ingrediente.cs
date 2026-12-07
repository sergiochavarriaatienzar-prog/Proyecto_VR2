using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRSimpleInteractable))]
public class Ingrediente : MonoBehaviour
{
    [SerializeField] string nombre = "lechuga";
    [SerializeField] float distanciaMaxima = 3.5f;

    XRSimpleInteractable interactable;
    Collider col;
    XRBaseInputInteractor mano;

    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        col = GetComponent<Collider>();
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
        if (mano != null && EstaCerca() && mano.activateInput.ReadWasPerformedThisFrame())
        {
            Usar();
        }
    }

    public void Usar()
    {
        Inventario.instancia.CambiarIngrediente(nombre);
        MostrarCartel();
    }

    public void MostrarCartel()
    {
        string mensaje = "Pulsa el gatillo para poner " + nombre;
        if (Inventario.instancia.Ingredientes.Contains(nombre))
        {
            mensaje = "Pulsa el gatillo para quitar " + nombre;
        }
        mensaje += "\nLlevas: " + Inventario.instancia.TextoIngredientes();

        Vector3 arriba = col.bounds.center + Vector3.up * col.bounds.extents.y;
        AvisoInteractuar.instancia.Mostrar(arriba, mensaje);
    }

    bool EstaCerca()
    {
        return Vector3.Distance(Camera.main.transform.position, transform.position) <= distanciaMaxima;
    }
}
