using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

// Usamos esta clase para pausar el juego y mostrar el menú de pausa.
public class MenuPausa : MonoBehaviour
{
    private VisualElement root;

    private Button bReiniciar;
    private Button bReanudar;
    private Button bSalirMenu;

    private bool pausado;

    private void OnEnable()
    {
        root = GetComponent<UIDocument>().rootVisualElement;

        bReiniciar = root.Q<Button>("RestartButton");
        bReanudar = root.Q<Button>("ResumeButton");
        bSalirMenu = root.Q<Button>("ExitMenuButton");

        bReiniciar.clicked += Reiniciar;
        bReanudar.clicked += Reanudar;
        bSalirMenu.clicked += SalirAlMenu;

        // Al empezar la partida el menú de pausa está oculto.
        root.style.display = DisplayStyle.None;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pausado) Reanudar();             // Osea si pulsas escape, vas al menu de pausa y luego vuelves a pausar escape volvera al juego.
            else Pausar();
        }
    }

    // Para el tiempo del juego y enseña el menú de pausa.
    private void Pausar()
    {
        pausado = true;
        Time.timeScale = 0f;
        root.style.display = DisplayStyle.Flex;
    }

    // Vuelve a poner el tiempo normal y oculta el menú de pausa.
    private void Reanudar()
    {
        pausado = false;
        Time.timeScale = 1f;
        root.style.display = DisplayStyle.None;
    }

    // Vuelve a cargar la escena actual desde el principio.
    private void Reiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Vuelve al menú principal.
    private void SalirAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuPrincipal");
    }

    private void OnDisable()
    {
        bReiniciar.clicked -= Reiniciar;
        bReanudar.clicked -= Reanudar;
        bSalirMenu.clicked -= SalirAlMenu;
    }
}