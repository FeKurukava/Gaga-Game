using UnityEngine;

public class ColisaoGaga : MonoBehaviour
{
    [Header("Manager")]
    [SerializeField] private GameOverManager gameOverManager;

    [Header("Limites de Altura (Posição Y)")]
    [Tooltip("Altura máxima que a Gaga pode subir antes de morrer")]
    [SerializeField] private float alturaMaxima = 5.5f;

    [Tooltip("Altura mínima (chão) antes de morrer")]
    [SerializeField] private float alturaMinima = -4.5f;

    [SerializeField] private bool usarLimitePorPosicao = true;

    private bool morreu = false;
    private Collider2D corpo;
    private Camera cameraDaFase;

    private void Start()
    {
        corpo = GetComponent<Collider2D>();
        cameraDaFase = Camera.main;
    }

    private void Update()
    {
        if (morreu)
            return;

        if (!usarLimitePorPosicao || !GagaVoo.jogoComecou)
            return;

        Vector3 topo = corpo.bounds.center;
        topo.y = corpo.bounds.max.y;
        bool tocouTeto = cameraDaFase != null
            ? cameraDaFase.WorldToViewportPoint(topo).y >= 0.98f
            : topo.y >= alturaMaxima;

        if (tocouTeto || transform.position.y <= alturaMinima)
            Morrer();
    }

    private void OnTriggerEnter2D(Collider2D outro)
    {
        if (morreu)
            return;

        // 1. Colisão com os pilares
        MoverObstaculo obstaculo = outro.GetComponentInParent<MoverObstaculo>();

        // 2. Colisão com os objetos de teto/chão invisíveis
        bool ehTetoOuChao = outro.gameObject.name.Contains("TetoInvisivel");

        if (obstaculo != null || ehTetoOuChao)
        {
            Morrer();
        }
    }

    private void Morrer()
    {
        morreu = true;

        if (gameOverManager != null)
        {
            gameOverManager.AtivarGameOver();
        }
    }
}