using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

// Usamos esta clase para mostrar la cinemática del comienzo viñeta a viñeta.
public class GestorCinematica : MonoBehaviour
{
    public UIDocument interfaz;
    public Sprite[] imagenes;
    public string[] textos;
    public float segundosPorVineta = 5f;

    private VisualElement imagen;
    private Label subtitulo;
    private int vinetaActual = 0;
    private float tiempo = 0f;

    void Start()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        imagen = root.Q("Imagen");
        subtitulo = root.Q<Label>("txtSubtitulo");
        root.Q<Button>("bSaltar").clicked += IrAlJuego;
        root.Q("Fondo").RegisterCallback<ClickEvent>(evt => SiguienteVineta());

        MostrarVineta();
    }

    void Update()
    {
        // Cuando acaba el tiempo de la viñeta, pasa a la siguiente.
        tiempo += Time.deltaTime;
        if (tiempo >= segundosPorVineta)
            SiguienteVineta();
    }

    // Pone la imagen y el texto de la viñeta actual.
    void MostrarVineta()
    {
        imagen.style.backgroundImage = new StyleBackground(Background.FromSprite(imagenes[vinetaActual]));
        subtitulo.text = textos[vinetaActual];
        tiempo = 0f;
    }

    // Pasa a la siguiente. Si era la última, empieza la partida.
    void SiguienteVineta()
    {
        vinetaActual++;
        if (vinetaActual < imagenes.Length)
            MostrarVineta();
        else
            IrAlJuego();
    }

    // Carga la escena de la partida.
    void IrAlJuego()
    {
        SceneManager.LoadScene("SalaVodoy");
    }
}