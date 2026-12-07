using System.Collections;
using UnityEngine;

public class SpawnerObstaculos : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] private GameObject obstaculoTelephone;

    [Header("Configuração de Espaçamento")]
    [Tooltip("Distância horizontal entre cada pilar (Aumente se quiser mais espaço entre eles)")]
    [SerializeField] private float distanciaEntreObstaculos = 5.0f;

    [Header("Ponto de Nascimento (Lado Direito)")]
    [Tooltip("1.0 é a borda direita da tela. 1.25f faz nascer totalmente invisível fora da tela.")]
    [SerializeField] private float viewportSpawnX = 1.25f;

    [Tooltip("Ponto onde fica o primeiro pilar ao iniciar (0.85f deixa 85% da tela livre para a Gaga)")]
    [SerializeField] private float viewportInicioPilares = 1.25f;

    [Header("Altura RND")]
    [SerializeField] private float alturaMinima = -1.25f;
    [SerializeField] private float alturaMaxima = 1.25f;

    private Camera cam;
    private Transform ultimoObstaculo;

    void Start()
    {
        cam = Camera.main;

        // Limpa a tela na frente da Gaga e coloca o primeiro pilar lá na borda direita
        CriarPilaresIniciais();
    }

    void Update()
    {
        // Se o jogo não começou, não gera nem move nada
        if (!GagaVoo.jogoComecou)
            return;

        float spawnX = ObterPosicaoXViewport(viewportSpawnX);

        // Quando o último pilar andou a distância configurada, gera o próximo fora da tela à direita
        if (ultimoObstaculo == null || ultimoObstaculo.position.x <= spawnX - distanciaEntreObstaculos)
        {
            GameObject novo = CriarObstaculo(spawnX);
            ultimoObstaculo = novo.transform;
        }
    }

    // =========================================================
    // PILARES INICIAIS (SÓ NO CANTO DIREITO DA TELA)
    // =========================================================

    void CriarPilaresIniciais()
    {
        float inicioX = ObterPosicaoXViewport(viewportInicioPilares);
        float spawnX = ObterPosicaoXViewport(viewportSpawnX);

        // Cria o primeiro pilar no canto direito visível e outro já fora da tela
        for (float x = inicioX; x <= spawnX + distanciaEntreObstaculos; x += distanciaEntreObstaculos)
        {
            GameObject novo = CriarObstaculo(x);
            ultimoObstaculo = novo.transform;
        }
    }

    // =========================================================
    // CÁLCULO DE POSIÇÃO NA TELA
    // =========================================================

    float ObterPosicaoXViewport(float viewportX)
    {
        float distanciaZ = Mathf.Abs(cam.transform.position.z);
        Vector3 pontoTela = new Vector3(viewportX, 0.5f, distanciaZ);
        return cam.ViewportToWorldPoint(pontoTela).x;
    }

    // =========================================================
    // CRIAÇÃO DO OBSTÁCULO
    // =========================================================

    GameObject CriarObstaculo(float x)
    {
        float y = Random.Range(alturaMinima, alturaMaxima);

        GameObject novo = Instantiate(
            obstaculoTelephone,
            new Vector3(x, y, 0f),
            Quaternion.identity
        );

        // Desativa scripts antigos de movimento se existirem no prefab
        MovimentoObstaculo0[] scriptsAntigos =
            novo.GetComponentsInChildren<MovimentoObstaculo0>(true);

        foreach (MovimentoObstaculo0 script in scriptsAntigos)
        {
            script.enabled = false;
        }

        return novo;
    }
}