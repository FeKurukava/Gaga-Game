using UnityEngine;
using UnityEngine.SceneManagement;

public class VitoriaManager : MonoBehaviour
{
    [Header("Tela de Vitoria")]
    [SerializeField] private GameObject painelVitoria;
    [SerializeField] private GameObject fundoEscurecido;

    private bool venceu = false;

    void Start()
    {
        // Garante que a tela de vitória começa escondida
        if (painelVitoria != null)
            painelVitoria.SetActive(false);

        // Garante que o fundo escuro começa escondido
        if (fundoEscurecido != null)
            fundoEscurecido.SetActive(false);
    }

    public void AtivarVitoria()
    {
        if (venceu)
            return;

        venceu = true;

        // Desbloqueia a próxima fase
        DesbloquearProximaFase();

        // Mostra o fundo escurecido
        if (fundoEscurecido != null)
        {
            fundoEscurecido.SetActive(true);
            fundoEscurecido.transform.SetAsLastSibling();
        }

        // Mostra o painel de vitória por cima
        if (painelVitoria != null)
        {
            painelVitoria.SetActive(true);
            painelVitoria.transform.SetAsLastSibling();
        }

        // Congela o jogo
        Time.timeScale = 0f;
    }

    void DesbloquearProximaFase()
    {
        string cenaAtual = SceneManager.GetActiveScene().name;

        if (cenaAtual == "Telephone")
        {
            PlayerPrefs.SetInt("AbracadabraDesbloqueada", 1);
            PlayerPrefs.Save();

            Debug.Log("ABRACADABRA DESBLOQUEADA!");
        }
        else if (cenaAtual == "Abracadabra")
        {
            PlayerPrefs.SetInt("PokerfaceDesbloqueada", 1);
            PlayerPrefs.Save();

            Debug.Log("POKERFACE DESBLOQUEADA!");
        }
        else if (cenaAtual == "PokerFace")
        {
            Debug.Log("TODAS AS FASES CONCLUÍDAS!");
        }
    }

    public void ProximaFase()
    {
        Time.timeScale = 1f;

        string cenaAtual = SceneManager.GetActiveScene().name;

        if (cenaAtual == "Telephone")
        {
            SceneManager.LoadScene("Abracadabra");
        }
        else if (cenaAtual == "Abracadabra")
        {
            SceneManager.LoadScene("PokerFace");
        }
        else
        {
            // Última fase
            SceneManager.LoadScene("SelecaoFase");
        }
    }

    public void VoltarSelecaoFases()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("SelecaoFase");
    }

    public void VoltarMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
}