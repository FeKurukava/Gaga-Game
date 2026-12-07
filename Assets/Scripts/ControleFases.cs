using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ControleFases : MonoBehaviour
{
    [Header("Abracadabra")]
    [SerializeField] private Button botaoJogo2;
    [SerializeField] private GameObject cadeadoJogo2;
    [SerializeField] private GameObject fundoPretoJogo2;

    [Header("Pokerface")]
    [SerializeField] private Button botaoJogo3;
    [SerializeField] private GameObject cadeadoJogo3;
    [SerializeField] private GameObject fundoPretoJogo3;

    void Start()
    {

    AtualizarFases();

    }

    void AtualizarFases()
    {
        // Verifica se Telephone foi concluída
        bool abracadabraLiberada =
            PlayerPrefs.GetInt("AbracadabraDesbloqueada", 0) == 1;

        // Verifica se Abracadabra foi concluída
        bool pokerfaceLiberada =
            PlayerPrefs.GetInt("PokerfaceDesbloqueada", 0) == 1;

        ConfigurarFase(
            botaoJogo2,
            cadeadoJogo2,
            fundoPretoJogo2,
            abracadabraLiberada
        );

        ConfigurarFase(
            botaoJogo3,
            cadeadoJogo3,
            fundoPretoJogo3,
            pokerfaceLiberada
        );
    }

    void ConfigurarFase(
        Button botao,
        GameObject cadeado,
        GameObject fundoPreto,
        bool liberada)
    {
        // Botão fica clicável somente quando a fase está liberada
        if (botao != null)
        {
            botao.interactable = liberada;
        }

        // Cadeado aparece somente quando está bloqueada
        if (cadeado != null)
        {
            cadeado.SetActive(!liberada);
        }

        // Fundo preto aparece somente quando está bloqueada
        if (fundoPreto != null)
        {
            fundoPreto.SetActive(!liberada);
        }
    }

    public void AbrirPlacar()
    {
        SceneManager.LoadScene("Placar");
    }

    public void BotaoJogo1()
    {
        SceneManager.LoadScene("Telephone");
    }

    public void BotaoJogo2()
    {
        if (PlayerPrefs.GetInt("AbracadabraDesbloqueada", 0) == 1)
        {
            SceneManager.LoadScene("Abracadabra");
        }
    }

    public void BotaoJogo3()
    {
        if (PlayerPrefs.GetInt("PokerfaceDesbloqueada", 0) == 1)
        {
            SceneManager.LoadScene("PokerFace");
        }
    }
}