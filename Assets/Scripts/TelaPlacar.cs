using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class TelaPlacar : MonoBehaviour
{
    [SerializeField] private Sprite fundo;
    [SerializeField] private TMP_FontAsset fonte;

    private string servidorPlacar => ApiConfig.PlacarUrl;

    private const int PorPagina = 8;

    private static readonly string[] Fases =
    {
        "Telephone",
        "Abracadabra",
        "PokerFace"
    };

    private static readonly string[] Rotulos =
    {
        "Telephone",
        "Abracadabra",
        "Poker Face"
    };

    // Paleta
    private static readonly Color Marfim =
        new Color32(255, 241, 214, 255);

    private static readonly Color Dourado =
        new Color32(255, 207, 121, 255);

    private static readonly Color DouradoEscuro =
        new Color32(190, 119, 67, 255);

    private static readonly Color RosaNeon =
        new Color32(255, 32, 132, 255);

    private static readonly Color RosaClaro =
        new Color32(255, 104, 170, 255);

    private static readonly Color Vinho =
        new Color32(72, 7, 45, 255);

    private static readonly Color VinhoClaro =
        new Color32(104, 13, 61, 255);

    private static readonly Color FundoPainel =
        new Color32(38, 3, 26, 245);

    private static readonly Color FundoLinha =
        new Color32(75, 8, 46, 245);


    [Serializable]
    private sealed class Registro
    {
        public string nome;
        public int tempo;
    }

    [Serializable]
    private sealed class Resposta
    {
        public Registro[] registros;
    }


    private readonly Button[] abas =
        new Button[Fases.Length];

    private readonly TextMeshProUGUI[,] linhas =
        new TextMeshProUGUI[PorPagina, 3];

    private readonly Image[] fundosLinhas =
        new Image[PorPagina];


    private Registro[] registros =
        Array.Empty<Registro>();

    private TextMeshProUGUI estado;
    private TextMeshProUGUI paginacao;

    private Button anterior;
    private Button proxima;
    private Button atualizar;

    private UnityWebRequest pedidoAtivo;

    private int fase;
    private int pagina;


    private void Start()
    {
        CriarInterface();
        SelecionarFase(0);
    }


    // =====================================================
    // INTERFACE
    // =====================================================

    private void CriarInterface()
    {
        RectTransform raiz = (RectTransform)transform;


        // ---------- FUNDO ----------

        Image palco = Imagem(
            raiz,
            "Palco",
            Color.white
        );

        palco.sprite = fundo;
        Esticar(palco.rectTransform);


        Image sombra = Imagem(
            raiz,
            "Sombra",
            new Color32(12, 0, 12, 190)
        );

        Esticar(sombra.rectTransform);


        // ---------- BRILHO EXTERNO ----------

        Image brilhoExterno = Imagem(
            raiz,
            "BrilhoExterno",
            new Color32(255, 25, 130, 85)
        );

        Posicionar(
            brilhoExterno.rectTransform,
            0,
            0,
            1270,
            934
        );


        // ---------- MOLDURA DOURADA ----------

        Image molduraDourada = Imagem(
            raiz,
            "MolduraDourada",
            Dourado
        );

        Posicionar(
            molduraDourada.rectTransform,
            0,
            0,
            1256,
            920
        );


        // ---------- MOLDURA ROSA ----------

        Image molduraRosa = Imagem(
            molduraDourada.rectTransform,
            "MolduraRosa",
            RosaNeon
        );

        Posicionar(
            molduraRosa.rectTransform,
            0,
            0,
            1248,
            912
        );


        // ---------- PAINEL PRINCIPAL ----------

        Image painel = Imagem(
            molduraRosa.rectTransform,
            "Painel",
            FundoPainel
        );

        Posicionar(
            painel.rectTransform,
            0,
            0,
            1238,
            902
        );

        RectTransform area = painel.rectTransform;


        // =================================================
        // TOPO DECORATIVO
        // =================================================

        Image topo = Imagem(
            area,
            "FaixaTopo",
            new Color32(92, 8, 52, 235)
        );

        Posicionar(
            topo.rectTransform,
            0,
            348,
            1160,
            124
        );


        // Luzes estilo passarela

        for (int i = 0; i < 13; i++)
        {
            Image luz = Imagem(
                topo.rectTransform,
                "Luz" + i,
                i % 2 == 0 ? Dourado : RosaClaro
            );

            Posicionar(
                luz.rectTransform,
                -510 + (i * 85),
                50,
                10,
                10
            );
        }


        TextMeshProUGUI coroa = Texto(
            topo.rectTransform,
            "Coroa",
            "♛",
            42,
            0,
            31,
            100,
            55
        );

        coroa.color = Dourado;


        TextMeshProUGUI titulo = Texto(
            topo.rectTransform,
            "Titulo",
            "Placar",
            59,
            0,
            -10,
            600,
            75
        );

        titulo.fontStyle =
            FontStyles.Bold |
            FontStyles.Italic;

        titulo.color = Marfim;

        titulo.outlineWidth = 0.18f;
        titulo.outlineColor =
            new Color32(125, 21, 70, 255);


        TextMeshProUGUI subtitulo = Texto(
            topo.rectTransform,
            "Subtitulo",
            "★  MELHORES TEMPOS  ★",
            21,
            0,
            -48,
            600,
            36
        );

        subtitulo.color = Dourado;


        // =================================================
        // SELETOR DE MÚSICA
        // =================================================

        TextMeshProUGUI musica = Texto(
            area,
            "LabelMusica",
            "MÚSICA",
            22,
            -492,
            247,
            150,
            40,
            TextAlignmentOptions.MidlineLeft
        );

        musica.color = Dourado;
        musica.fontStyle = FontStyles.Bold;


        for (int i = 0; i < Fases.Length; i++)
        {
            int indice = i;

            abas[i] = Botao(
                area,
                "Aba" + Fases[i],
                Rotulos[i],
                (i - 1) * 330,
                201,
                310,
                () => SelecionarFase(indice)
            );
        }


        // =================================================
        // CABEÇALHO
        // =================================================

        Image separador = Imagem(
            area,
            "Separador",
            DouradoEscuro
        );

        Posicionar(
            separador.rectTransform,
            0,
            157,
            1080,
            2
        );


        TextMeshProUGUI colunaPosicao = Texto(
            area,
            "ColunaPosicao",
            "POSIÇÃO",
            22,
            -455,
            130,
            150,
            40
        );

        colunaPosicao.color = Dourado;


        TextMeshProUGUI colunaJogador = Texto(
            area,
            "ColunaJogador",
            "JOGADOR",
            22,
            -45,
            130,
            600,
            40,
            TextAlignmentOptions.MidlineLeft
        );

        colunaJogador.color = Dourado;


        TextMeshProUGUI colunaTempo = Texto(
            area,
            "ColunaTempo",
            "MELHOR TEMPO",
            22,
            420,
            130,
            230,
            40
        );

        colunaTempo.color = Dourado;


        // =================================================
        // LINHAS DO RANKING
        // =================================================

        for (int i = 0; i < PorPagina; i++)
        {
            Image brilhoLinha = Imagem(
                area,
                "BrilhoLinha" + (i + 1),
                new Color32(255, 35, 130, 50)
            );

            Posicionar(
                brilhoLinha.rectTransform,
                0,
                82 - (i * 53),
                1106,
                48
            );


            Image fundoLinha = Imagem(
                area,
                "Linha" + (i + 1),
                FundoLinha
            );

            Posicionar(
                fundoLinha.rectTransform,
                0,
                82 - (i * 53),
                1098,
                44
            );

            fundosLinhas[i] = fundoLinha;


            linhas[i, 0] = Texto(
                fundoLinha.rectTransform,
                "Posicao",
                "",
                25,
                -455,
                0,
                150,
                42
            );


            linhas[i, 1] = Texto(
                fundoLinha.rectTransform,
                "Jogador",
                "",
                27,
                -42,
                0,
                610,
                42,
                TextAlignmentOptions.MidlineLeft
            );


            linhas[i, 2] = Texto(
                fundoLinha.rectTransform,
                "Tempo",
                "",
                27,
                415,
                0,
                230,
                42
            );
        }


        // =================================================
        // ESTADO
        // =================================================

        estado = Texto(
            area,
            "Estado",
            "",
            25,
            0,
            -331,
            1050,
            45
        );

        estado.color = Marfim;


        // =================================================
        // RODAPÉ
        // =================================================

        Image linhaInferior = Imagem(
            area,
            "LinhaInferior",
            DouradoEscuro
        );

        Posicionar(
            linhaInferior.rectTransform,
            0,
            -350,
            1080,
            2
        );


        Botao(
            area,
            "BotaoVoltar",
            "VOLTAR",
            -430,
            -395,
            220,
            () => SceneManager.LoadScene("SelecaoFase")
        );


        atualizar = Botao(
            area,
            "BotaoAtualizar",
            "ATUALIZAR",
            430,
            -395,
            220,
            AtualizarPlacar
        );


        anterior = Botao(
            area,
            "BotaoPaginaAnterior",
            "<",
            -140,
            -395,
            70,
            () => TrocarPagina(-1)
        );


        proxima = Botao(
            area,
            "BotaoProximaPagina",
            ">",
            140,
            -395,
            70,
            () => TrocarPagina(1)
        );


        paginacao = Texto(
            area,
            "Pagina",
            "",
            23,
            0,
            -395,
            180,
            48
        );

        paginacao.color = Dourado;
    }


    // =====================================================
    // FASE
    // =====================================================

    private void SelecionarFase(int indice)
    {
        fase = indice;

        for (int i = 0; i < abas.Length; i++)
        {
            Image imagem = abas[i].image;

            imagem.color =
                i == fase
                    ? RosaNeon
                    : Vinho;

            TextMeshProUGUI texto =
                abas[i].GetComponentInChildren<TextMeshProUGUI>();

            if (texto != null)
            {
                texto.color =
                    i == fase
                        ? Color.white
                        : Marfim;
            }
        }

        AtualizarPlacar();
    }


    // =====================================================
    // API
    // =====================================================

    private void AtualizarPlacar()
    {
        pedidoAtivo?.Abort();

        pagina = 0;

        registros =
            Array.Empty<Registro>();

        MostrarPagina();

        estado.text =
            "Carregando recordes...";

        atualizar.interactable = false;

        StartCoroutine(
            ConsultarPlacar(Fases[fase])
        );
    }


    private IEnumerator ConsultarPlacar(
        string musica
    )
    {
        string url =
            servidorPlacar +
            "?fase=" +
            UnityWebRequest.EscapeURL(musica);


        using UnityWebRequest pedido =
            UnityWebRequest.Get(url);

        pedidoAtivo = pedido;

        pedido.timeout = 8;

        yield return pedido.SendWebRequest();


        if (pedidoAtivo != pedido)
            yield break;


        pedidoAtivo = null;

        atualizar.interactable = true;


        if (pedido.result !=
            UnityWebRequest.Result.Success)
        {
            estado.text =
                "Placar indisponível. Tente atualizar.";

            yield break;
        }


        try
        {
            string json =
                "{\"registros\":" +
                pedido.downloadHandler.text +
                "}";


            Resposta resposta =
                JsonUtility.FromJson<Resposta>(json);


            registros =
                resposta?.registros ??
                Array.Empty<Registro>();
        }
        catch (ArgumentException)
        {
            estado.text =
                "O servidor enviou uma resposta inválida.";

            yield break;
        }


        estado.text =
            registros.Length == 0
                ? "Ainda sem recordes nesta música."
                : "";


        MostrarPagina();
    }


    // =====================================================
    // PAGINAÇÃO
    // =====================================================

    private void TrocarPagina(
        int direcao
    )
    {
        pagina += direcao;

        MostrarPagina();
    }


    private void MostrarPagina()
    {
        int inicio =
            pagina * PorPagina;


        for (int i = 0; i < PorPagina; i++)
        {
            int posicao =
                inicio + i;


            bool temRegistro =
                posicao < registros.Length;


            fundosLinhas[i]
                .transform.parent
                .Find("BrilhoLinha" + (i + 1))
                ?.gameObject
                .SetActive(temRegistro);


            fundosLinhas[i]
                .gameObject
                .SetActive(temRegistro);


            if (!temRegistro)
                continue;


            Registro registro =
                registros[posicao];


            int ms =
                registro.tempo;


            // Destaques do TOP 3

            if (posicao == 0)
            {
                fundosLinhas[i].color =
                    new Color32(
                        116,
                        24,
                        59,
                        255
                    );

                linhas[i, 0].color =
                    Dourado;

                linhas[i, 1].color =
                    Dourado;

                linhas[i, 2].color =
                    Dourado;

                linhas[i, 0].fontStyle =
                    FontStyles.Bold;

                linhas[i, 1].fontStyle =
                    FontStyles.Bold;
            }
            else if (posicao == 1)
            {
                fundosLinhas[i].color =
                    new Color32(
                        91,
                        18,
                        57,
                        255
                    );

                linhas[i, 0].color =
                    Marfim;

                linhas[i, 1].color =
                    Marfim;

                linhas[i, 2].color =
                    Marfim;
            }
            else if (posicao == 2)
            {
                fundosLinhas[i].color =
                    new Color32(
                        84,
                        12,
                        51,
                        255
                    );

                linhas[i, 0].color =
                    RosaClaro;

                linhas[i, 1].color =
                    Marfim;

                linhas[i, 2].color =
                    Marfim;
            }
            else
            {
                fundosLinhas[i].color =
                    FundoLinha;

                linhas[i, 0].color =
                    Marfim;

                linhas[i, 1].color =
                    Marfim;

                linhas[i, 2].color =
                    Marfim;

                linhas[i, 0].fontStyle =
                    FontStyles.Normal;

                linhas[i, 1].fontStyle =
                    FontStyles.Normal;
            }


            linhas[i, 0].text =
                (posicao + 1) + "º";


            linhas[i, 1].text =
                registro.nome;


            linhas[i, 2].text =
                $"{ms / 60000:00}:" +
                $"{ms / 1000 % 60:00}." +
                $"{ms % 1000:000}";
        }


        int total =
            Mathf.CeilToInt(
                registros.Length /
                (float)PorPagina
            );


        anterior.gameObject
            .SetActive(total > 1);

        proxima.gameObject
            .SetActive(total > 1);


        anterior.interactable =
            pagina > 0;

        proxima.interactable =
            pagina + 1 < total;


        paginacao.text =
            total > 1
                ? $"{pagina + 1} / {total}"
                : "";
    }


    // =====================================================
    // FINALIZAÇÃO
    // =====================================================

    private void OnDestroy()
    {
        pedidoAtivo?.Abort();
        pedidoAtivo?.Dispose();
    }


    // =====================================================
    // BOTÃO
    // =====================================================

    private Button Botao(
        RectTransform pai,
        string nome,
        string rotulo,
        int x,
        int y,
        int largura,
        UnityEngine.Events.UnityAction acao
    )
    {
        Image brilho = Imagem(
            pai,
            nome + "Brilho",
            new Color32(
                255,
                38,
                135,
                65
            )
        );

        Posicionar(
            brilho.rectTransform,
            x,
            y,
            largura + 8,
            66
        );


        Image fundoBotao = Imagem(
            pai,
            nome,
            VinhoClaro
        );

        fundoBotao.raycastTarget = true;


        Posicionar(
            fundoBotao.rectTransform,
            x,
            y,
            largura,
            58
        );


        Outline contorno =
            fundoBotao.gameObject
                .AddComponent<Outline>();

        contorno.effectColor =
            RosaClaro;

        contorno.effectDistance =
            new Vector2(1.5f, -1.5f);


        Button botao =
            fundoBotao.gameObject
                .AddComponent<Button>();


        botao.targetGraphic =
            fundoBotao;


        ColorBlock cores =
            botao.colors;

        cores.normalColor =
            Color.white;

        cores.highlightedColor =
            new Color32(
                255,
                150,
                195,
                255
            );

        cores.pressedColor =
            new Color32(
                215,
                71,
                137,
                255
            );

        cores.selectedColor =
            Color.white;

        botao.colors =
            cores;


        botao.onClick
            .AddListener(acao);


        TextMeshProUGUI texto =
            Texto(
                fundoBotao.rectTransform,
                "Rotulo",
                rotulo,
                25,
                0,
                0,
                largura - 10,
                52
            );

        texto.fontStyle =
            FontStyles.Bold;


        return botao;
    }


    // =====================================================
    // TEXTO
    // =====================================================

    private TextMeshProUGUI Texto(
        RectTransform pai,
        string nome,
        string valor,
        int tamanho,
        int x,
        int y,
        int largura,
        int altura,
        TextAlignmentOptions alinhamento =
            TextAlignmentOptions.Center
    )
    {
        RectTransform rect =
            Novo(pai, nome);


        Posicionar(
            rect,
            x,
            y,
            largura,
            altura
        );


        TextMeshProUGUI texto =
            rect.gameObject
                .AddComponent<TextMeshProUGUI>();


        texto.font =
            fonte;

        texto.fontSize =
            tamanho;

        texto.color =
            Marfim;

        texto.alignment =
            alinhamento;

        texto.raycastTarget =
            false;

        texto.richText =
            false;

        texto.text =
            valor;


        return texto;
    }


    // =====================================================
    // IMAGEM
    // =====================================================

    private static Image Imagem(
        RectTransform pai,
        string nome,
        Color cor
    )
    {
        Image imagem =
            Novo(pai, nome)
                .gameObject
                .AddComponent<Image>();


        imagem.color =
            cor;

        imagem.raycastTarget =
            false;


        return imagem;
    }


    // =====================================================
    // OBJETO
    // =====================================================

    private static RectTransform Novo(
        RectTransform pai,
        string nome
    )
    {
        GameObject objeto =
            new GameObject(
                nome,
                typeof(RectTransform)
            );


        objeto.layer =
            pai.gameObject.layer;


        RectTransform rect =
            (RectTransform)objeto.transform;


        rect.SetParent(
            pai,
            false
        );


        return rect;
    }


    // =====================================================
    // POSICIONAMENTO
    // =====================================================

    private static void Posicionar(
        RectTransform rect,
        int x,
        int y,
        int largura,
        int altura
    )
    {
        rect.anchorMin =
            new Vector2(0.5f, 0.5f);

        rect.anchorMax =
            new Vector2(0.5f, 0.5f);


        rect.anchoredPosition =
            new Vector2(x, y);


        rect.sizeDelta =
            new Vector2(
                largura,
                altura
            );
    }


    private static void Esticar(
        RectTransform rect
    )
    {
        rect.anchorMin =
            Vector2.zero;

        rect.anchorMax =
            Vector2.one;

        rect.offsetMin =
            Vector2.zero;

        rect.offsetMax =
            Vector2.zero;
    }
}