using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GerenciadorMusica : MonoBehaviour
{
    [Header("Musica")]
    [SerializeField] private AudioSource musica;

    [Header("Progresso")]
    [SerializeField] private Slider barraProgresso;

    [Header("Tempo")]
    [SerializeField] private TMP_Text textoTempo;
    [SerializeField] private string tituloTempo = "TEMPO";

    [Header("Vitoria")]
    [SerializeField] private VitoriaManager vitoriaManager;

#if UNITY_WEBGL && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")]
    private static extern void RegistrarTempoWeb(string fase, int milissegundos, string apelido);
#endif

    private double inicioDaPartida;

    private float TempoSobrevivido => musicaComecou && musica.clip != null
        ? Mathf.Min((float)(Time.timeAsDouble - inicioDaPartida), musica.clip.length)
        : 0f;

    private void RegistrarResultado(int milissegundos)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        RegistrarTempoWeb(gameObject.scene.name, milissegundos, PlayerPrefs.GetString(TelaApelido.ChaveApelido));
#endif
    }

    private bool musicaComecou = false;
    private bool faseTerminou = false;

    public bool AudioPronto => musica.clip.loadState == AudioDataLoadState.Loaded;

    void Start()
    {
        if (musica.clip.loadState == AudioDataLoadState.Unloaded)
            musica.clip.LoadAudioData();

        // Barra começa vazia
        if (barraProgresso != null)
        {
            barraProgresso.value = 0f;
        }

        // Tempo começa em 00:00
        if (textoTempo != null)
        {
            textoTempo.text = $"{tituloTempo}\n00:00";
        }
    }

    void Update()
    {
        if (!musicaComecou || faseTerminou)
            return;

        AtualizarBarra();
        AtualizarTempo();
        VerificarVitoria();
    }

    public void ComecarMusica()
    {
        inicioDaPartida = Time.timeAsDouble;
        musicaComecou = true;

        musica.Play();
    }

    void AtualizarBarra()
    {
        if (musica.clip == null || barraProgresso == null)
            return;

        barraProgresso.value =
            TempoSobrevivido / musica.clip.length;
    }

    void AtualizarTempo()
    {
        if (textoTempo == null)
            return;

        int tempoTotal = Mathf.FloorToInt(TempoSobrevivido);

        int minutos = tempoTotal / 60;
        int segundos = tempoTotal % 60;

        textoTempo.text =
            $"{tituloTempo}\n{minutos:00}:{segundos:00}";
    }

    void VerificarVitoria()
    {
        if (musica.clip == null)
            return;

        if (TempoSobrevivido >= musica.clip.length)
        {
            VencerFase();
        }
    }

    void VencerFase()
    {
        if (faseTerminou)
            return;

        faseTerminou = true;

        RegistrarResultado(Mathf.RoundToInt(musica.clip.length * 1000f));

        // Completa a barra
        if (barraProgresso != null)
        {
            barraProgresso.value = 1f;
        }

        Debug.Log("FASE CONCLUIDA!");

        // Chama o gerenciador da tela de vitória
        if (vitoriaManager != null)
        {
            vitoriaManager.AtivarVitoria();
        }
    }

    public void PararPorGameOver()
    {
        if (faseTerminou)
            return;

        if (musicaComecou && musica.clip != null)
            RegistrarResultado(Mathf.RoundToInt(TempoSobrevivido * 1000f));

        // Salva o tempo exato em que perdeu
        AtualizarTempo();

        faseTerminou = true;

        musica.Stop();
    }
}