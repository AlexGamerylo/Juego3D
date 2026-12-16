using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Controla la salida, las vueltas, el tiempo, la posición y el final de la carrera.</summary>
public class CarreraManager : MonoBehaviour
{
    public static CarreraManager Instance;

    public Auto jugador;
    public Auto[] rivales;
    public int vueltas = 3;

    public Text textoVuelta;
    public Text textoPosicion;
    public Text textoTiempo;
    public Text textoVelocidad;
    public Text textoCentro;
    public GameObject ayuda;
    public GameObject panelFinal;
    public Text textoResultado;

    public AudioSource audioSource;
    public AudioClip sonidoConteo;
    public AudioClip sonidoSalida;

    /// <summary>Falso durante la cuenta regresiva y al terminar; los autos no aceleran sin esto.</summary>
    public bool EnCarrera { get; private set; }

    private bool terminada;
    private float tiempo;
    private float inicioVuelta;
    private float mejorVuelta;
    private int vueltasHechas;

    void Awake()
    {
        Instance = this;
        panelFinal.SetActive(false);
    }

    IEnumerator Start()
    {
        ActualizarTextos();
        for (int i = 3; i > 0; i--)
        {
            textoCentro.text = i.ToString();
            audioSource.PlayOneShot(sonidoConteo);
            yield return new WaitForSeconds(1f);
        }

        EnCarrera = true;
        textoCentro.text = "¡YA!";
        audioSource.PlayOneShot(sonidoSalida);
        yield return new WaitForSeconds(1f);
        textoCentro.text = "";
        ayuda.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) Application.Quit();

        if (terminada)
        {
            if (Input.GetKeyDown(KeyCode.Return)) Reiniciar();
            return;
        }
        if (!EnCarrera) return;

        tiempo += Time.deltaTime;

        if (jugador.VueltasCompletas > vueltasHechas)
        {
            vueltasHechas++;
            float duracion = tiempo - inicioVuelta;
            if (mejorVuelta == 0f || duracion < mejorVuelta) mejorVuelta = duracion;
            inicioVuelta = tiempo;

            if (vueltasHechas >= vueltas) Terminar();
            else if (vueltasHechas == vueltas - 1) StartCoroutine(Mensaje("¡ÚLTIMA VUELTA!"));
        }

        ActualizarTextos();
    }

    void ActualizarTextos()
    {
        textoVuelta.text = "Vuelta " + Mathf.Min(vueltasHechas + 1, vueltas) + "/" + vueltas;
        textoPosicion.text = Posicion() + "° de " + (rivales.Length + 1);
        textoTiempo.text = Formato(tiempo) + (mejorVuelta > 0f ? "\nMejor " + Formato(mejorVuelta) : "");
        textoVelocidad.text = Mathf.RoundToInt(Mathf.Abs(jugador.Velocidad) * 3.6f) + " km/h";
    }

    // Gana posición quien recorrió más puntos de la pista, no quien está más cerca de la meta
    int Posicion()
    {
        int posicion = 1;
        foreach (Auto rival in rivales)
            if (rival.avance > jugador.avance) posicion++;
        return posicion;
    }

    void Terminar()
    {
        terminada = true;
        EnCarrera = false;
        int posicion = Posicion();
        textoCentro.text = "";
        textoResultado.text = (posicion == 1 ? "¡GANASTE!" : "Llegaste " + posicion + "°")
            + "\n\nTiempo  " + Formato(tiempo)
            + "\nMejor vuelta  " + Formato(mejorVuelta);
        panelFinal.SetActive(true);
    }

    IEnumerator Mensaje(string mensaje)
    {
        textoCentro.text = mensaje;
        yield return new WaitForSeconds(2f);
        if (!terminada) textoCentro.text = "";
    }

    string Formato(float segundos)
    {
        int minutos = (int)(segundos / 60f);
        return minutos + ":" + (segundos - minutos * 60).ToString("00.00");
    }

    /// <summary>Recarga la carrera. Lo llaman el botón del panel final y la tecla Enter.</summary>
    public void Reiniciar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
