using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [Header("Tela de Game Over")]
    [SerializeField] private GameObject painelGameOver;
    [SerializeField] private GameObject fundoEscurecido;

    [Header("Musica")]
    [SerializeField] private GerenciadorMusica gerenciadorMusica;

    private bool gameOver = false;

    void Start()
    {
        Time.timeScale = 1f;

        // Começam escondidos
        if (painelGameOver != null)
            painelGameOver.SetActive(false);

        if (fundoEscurecido != null)
            fundoEscurecido.SetActive(false);
    }

    public void AtivarGameOver()
    {
        if (gameOver)
            return;

        gameOver = true;

        // Para a música
        if (gerenciadorMusica != null)
            gerenciadorMusica.PararPorGameOver();

        // Escurece o fundo
        if (fundoEscurecido != null)
        {
            fundoEscurecido.SetActive(true);
            fundoEscurecido.transform.SetAsLastSibling();
        }

        // Mostra o painel por cima do fundo escuro
        if (painelGameOver != null)
        {
            AjustarPainelTelephone();
            painelGameOver.SetActive(true);
            painelGameOver.transform.SetAsLastSibling();
        }

        // Congela o jogo
        Time.timeScale = 0f;
    }

    void OnEnable()
    {
        if (painelGameOver != null && painelGameOver.activeInHierarchy)
            AjustarPainelTelephone();
    }

    private void AjustarPainelTelephone()
    {
        if (gameObject.scene.name != "Telephone")
            return;

        Transform painel = painelGameOver.transform;
        RectTransform botaoTentar = painel.Find("BotaoTenteNovamente") as RectTransform;
        RectTransform botaoSelecao = painel.Find("BotaoSelecao") as RectTransform;
        TMP_Text tempo;
        Transform objetoTempo = painel.Find("TextoTempo");
        if (objetoTempo == null || !objetoTempo.TryGetComponent(out tempo))
            return;

        // Use o tempo final registrado antes de parar a musica.
        string valor = tempo.text.Substring(tempo.text.LastIndexOf('\n') + 1).Trim();
        tempo.richText = true;
        tempo.enableAutoSizing = false;
        tempo.alignment = TextAlignmentOptions.Center;
        tempo.color = new Color32(255, 240, 213, 255);
        tempo.fontSize = 48;
        tempo.text = "<size=21><color=#F8C895><cspace=2>TEMPO DE SOBREVIVÊNCIA</cspace></color></size>\n" + valor;
        Posicionar(tempo.rectTransform, 0f, -45f, 560f, 110f);
        Posicionar(botaoTentar, -184f, -175f, 330f, 85f);
        Posicionar(botaoSelecao, 184f, -175f, 330f, 85f);
    }

    private static void Posicionar(RectTransform item, float x, float y, float largura, float altura)
    {
        if (item == null)
            return;

        item.anchorMin = item.anchorMax = item.pivot = new Vector2(0.5f, 0.5f);
        item.anchoredPosition = new Vector2(x, y);
        item.sizeDelta = new Vector2(largura, altura);
    }

    public void TentarNovamente()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void VoltarMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("Menu");
    }

    public void VoltarSelecaoFases()
{
    Time.timeScale = 1f;
    SceneManager.LoadScene("SelecaoFase");
}
}