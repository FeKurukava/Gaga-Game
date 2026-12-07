using UnityEngine;
using UnityEngine.InputSystem;

public class GagaVoo : MonoBehaviour
{
    [Header("Voo")]
    [SerializeField] private float forcaVoo = 6f;
    [SerializeField] private float gravidade = 1.8f;

    [SerializeField] private Texture2D imagemInicio;
    [SerializeField] private GerenciadorMusica gerenciadorMusica;
    [SerializeField, Range(0f, 1f)] private float posicaoHorizontal = 0.24f;

    private Rigidbody2D rb;

    public static bool jogoComecou = false;

    void Awake()
    {
        jogoComecou = false;

        rb = GetComponent<Rigidbody2D>();

        // Gaga começa completamente parada.
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;
    }

    void Start()
    {
        Camera cameraDaFase = Camera.main;
        if (cameraDaFase == null)
            return;

        Vector3 viewport = cameraDaFase.WorldToViewportPoint(transform.position);
        viewport.x = posicaoHorizontal;
        Vector3 posicao = cameraDaFase.ViewportToWorldPoint(viewport);
        rb.position = new Vector2(posicao.x, rb.position.y);
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (!jogoComecou)
            {
                ComecarJogo();
            }
            else
            {
                Voar();
            }
        }
    }

    void ComecarJogo()
    {
        if (gerenciadorMusica != null && !gerenciadorMusica.AudioPronto)
            return;

        gerenciadorMusica?.ComecarMusica();
        jogoComecou = true;

        rb.gravityScale = gravidade;

        Voar();
    }

    void Voar()
    {
        rb.linearVelocity = Vector2.zero;

        rb.AddForce(
            Vector2.up * forcaVoo,
            ForceMode2D.Impulse
        );
    }

    void OnGUI()
    {
        if (jogoComecou || Time.timeScale == 0f)
            return;

        GUIStyle estilo = new GUIStyle(GUI.skin.label);

        estilo.alignment = TextAnchor.MiddleCenter;
        estilo.fontSize = 32;
        estilo.fontStyle = FontStyle.Bold;
        estilo.normal.textColor = Color.white;

        float largura = 500f;
        float altura = 80f;

        Rect area = new Rect(
            (Screen.width - largura) / 2f,
            (Screen.height - altura) / 2f + 80f,
            largura,
            altura
        );

        if (gerenciadorMusica != null && !gerenciadorMusica.AudioPronto)
        {
            GUI.Label(area, "CARREGANDO MÚSICA...", estilo);
            return;
        }

        if (imagemInicio != null)
        {
            GUI.DrawTexture(area, imagemInicio, ScaleMode.ScaleToFit);
            return;
        }

        GUI.Label(
            area,
            "APERTE ESPAÇO",
            estilo
        );
    }
}