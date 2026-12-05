using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    public GameObject menuOpciones;
    public GameObject menuLogros;
    public GameObject menuConfirmacionSalir;
    private VisualElement botones;
    private Button bJugar;
    private Button bOpciones;
    private Button bLogros;
    private Button bSalir;
    private VisualElement pantallaPartida;
    private Button bNuevaPartida;
    private Button bCargarPartida;
    private Button bVolver;
    private VisualElement titulo;
    private VisualElement gato;
    private static bool portadaVista = false;

    private void OnEnable()
    {
        UIDocument uIDocument = GetComponent<UIDocument>();
        VisualElement root = uIDocument.rootVisualElement;

        botones = root.Q("Botones");
        bJugar = root.Q<Button>("bJugar");
        bOpciones = root.Q<Button>("bOpciones");
        bLogros = root.Q<Button>("bLogros");
        bSalir = root.Q<Button>("bSalir");
        pantallaPartida = root.Q("PantallaPartida");
        bNuevaPartida = root.Q<Button>("bNuevaPartida");
        bCargarPartida = root.Q<Button>("bCargarPartida");
        bVolver = root.Q<Button>("bVolver");
        titulo = root.Q("Titulo");
        gato = root.Q("Gato");

        titulo.RegisterCallback<ClickEvent>(ClickPortada);
        gato.RegisterCallback<ClickEvent>(ClickPortada);

        if (portadaVista)
        {
            MostrarMenu();
        }
        else
        {
            OcultarMenu();
        }

        bJugar.clicked += Jugar;
        bOpciones.clicked += MostrarAjustes;
        bLogros.clicked += MostrarLogros;
        bSalir.clicked += Salir;

        bNuevaPartida.clicked += NuevaPartida;
        bCargarPartida.clicked += CargarPartida;
        bVolver.clicked += Volver;
    }

    private void ClickPortada(ClickEvent evt)
    {
        portadaVista = !portadaVista;

        if (portadaVista)
        {
            MostrarMenu();
        }
        else
        {
            OcultarMenu();
        }
    }

    private void MostrarMenu()
    {
        botones.style.display = DisplayStyle.Flex;
        pantallaPartida.style.display = DisplayStyle.None;
    }

    private void OcultarMenu()
    {
        pantallaPartida.style.display = DisplayStyle.None;
        botones.style.display = DisplayStyle.None;
    }

    private void Jugar()
    {
        botones.style.display = DisplayStyle.None;
        pantallaPartida.style.display = DisplayStyle.Flex;
    }
    private void Volver()
    {
        pantallaPartida.style.display = DisplayStyle.None;
        botones.style.display = DisplayStyle.Flex;
    }

    private void NuevaPartida()
    {
        SceneManager.LoadScene("CinematicaComienzo");
    }


    private void CargarPartida()
    {

    }

    private void MostrarAjustes()
    {
        menuOpciones.GetComponent<MenuOpciones>().Abrir(gameObject);
    }

    private void MostrarLogros()
    {
        menuLogros.SetActive(true);
        gameObject.SetActive(false);
    }

    private void Salir()
    {
        menuConfirmacionSalir.SetActive(true);
        gameObject.SetActive(false);
    }
    private void OnDisable()
    { 
        titulo?.UnregisterCallback<ClickEvent>(ClickPortada);
        gato?.UnregisterCallback<ClickEvent>(ClickPortada);

        bJugar.clicked -= Jugar;
        bOpciones.clicked -= MostrarAjustes;
        bLogros.clicked -= MostrarLogros;
        bSalir.clicked -= Salir;

        bNuevaPartida.clicked -= NuevaPartida;
        bCargarPartida.clicked -= CargarPartida;
        bVolver.clicked -= Volver;
    }
}