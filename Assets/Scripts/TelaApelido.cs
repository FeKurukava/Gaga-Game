using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class TelaApelido : MonoBehaviour
{
    public const string ChaveApelido = "ApelidoPlacar";

    [SerializeField] private Sprite fundo;
    [SerializeField] private TMP_FontAsset fonte;

    private static readonly Color Marfim = new Color32(255, 235, 201, 255);
    private static readonly Color Dourado = new Color32(226, 171, 114, 255);
    private TMP_InputField campo;
    private TextMeshProUGUI aviso;

    private void Start()
    {
        RectTransform raiz = (RectTransform)transform;
        Image palco = CriarImagem(raiz, "Palco", Color.white);
        palco.sprite = fundo;
        Esticar(palco.rectTransform);
        Esticar(CriarImagem(raiz, "Sombra", new Color32(16, 3, 17, 130)).rectTransform);

        Image moldura = CriarImagem(raiz, "Moldura", Dourado);
        Posicionar(moldura.rectTransform, 0, 0, 840, 510);
        Image painel = CriarImagem(moldura.rectTransform, "PainelApelido", new Color32(51, 9, 33, 255));
        Posicionar(painel.rectTransform, 0, 0, 832, 502);
        RectTransform conteudo = painel.rectTransform;

        Texto(conteudo, "Titulo", "Seu nome no placar", 54, 0, 160, 740, 80, FontStyles.Bold | FontStyles.Italic);
        Texto(conteudo, "Descricao", "Use um apelido para identificar seus recordes.", 27, 0, 91, 740, 48);
        CriarCampo(conteudo);
        aviso = Texto(conteudo, "Aviso", "", 23, 0, -68, 740, 44);
        aviso.color = Dourado;
        CriarBotao(conteudo, "BotaoVoltar", "Voltar", -198, new Color32(80, 29, 54, 255), () => SceneManager.LoadScene("Menu"));
        CriarBotao(conteudo, "BotaoContinuar", "Continuar", 198, new Color32(152, 33, 76, 255), Confirmar);
    }

    private void CriarCampo(RectTransform painel)
    {
        Image imagem = CriarImagem(painel, "CampoApelido", new Color32(27, 5, 19, 255));
        Posicionar(imagem.rectTransform, 0, 10, 660, 74);
        campo = imagem.gameObject.AddComponent<TMP_InputField>();
        campo.targetGraphic = imagem;
        RectTransform area = NovoObjeto(imagem.rectTransform, "AreaDeTexto");
        Esticar(area, 20, 5);
        area.gameObject.AddComponent<RectMask2D>();
        TextMeshProUGUI texto = Texto(area, "Apelido", "", 34, 0, 0, 0, 0);
        TextMeshProUGUI dica = Texto(area, "Dica", "Digite seu apelido", 34, 0, 0, 0, 0);
        texto.alignment = dica.alignment = TextAlignmentOptions.MidlineLeft;
        dica.color = new Color32(212, 170, 183, 255);
        Esticar(texto.rectTransform);
        Esticar(dica.rectTransform);
        campo.textViewport = area;
        campo.textComponent = texto;
        campo.placeholder = dica;
        campo.characterLimit = 24;
        campo.lineType = TMP_InputField.LineType.SingleLine;
        campo.caretColor = Marfim;
        campo.customCaretColor = true;
        campo.text = PlayerPrefs.GetString(ChaveApelido);
        campo.onSubmit.AddListener(_ => Confirmar());
        EventSystem.current?.SetSelectedGameObject(campo.gameObject);
    }

    private void Confirmar()
    {
        string apelido = campo.text.Trim();
        if (!Regex.IsMatch(apelido, @"\A[\p{L}\p{N} _.-]{2,24}\z"))
        {
            aviso.text = "Use de 2 a 24 letras, números, espaços, pontos, hífens ou sublinhados.";
            campo.ActivateInputField();
            return;
        }

        PlayerPrefs.SetString(ChaveApelido, apelido);
        PlayerPrefs.Save();
        SceneManager.LoadScene("SelecaoFase");
    }

    private void CriarBotao(RectTransform painel, string nome, string rotulo, int x, Color cor, UnityEngine.Events.UnityAction acao)
    {
        Image imagem = CriarImagem(painel, nome, cor);
        Posicionar(imagem.rectTransform, x, -148, 340, 70);
        Button botao = imagem.gameObject.AddComponent<Button>();
        botao.targetGraphic = imagem;
        botao.onClick.AddListener(acao);
        Texto(imagem.rectTransform, "Rotulo", rotulo, 32, 0, 0, 320, 62, FontStyles.Bold);
    }

    private TextMeshProUGUI Texto(RectTransform pai, string nome, string conteudo, int tamanho, int x, int y,
        int largura, int altura, FontStyles estilo = FontStyles.Normal)
    {
        RectTransform rect = NovoObjeto(pai, nome);
        Posicionar(rect, x, y, largura, altura);
        TextMeshProUGUI texto = rect.gameObject.AddComponent<TextMeshProUGUI>();
        texto.font = fonte;
        texto.fontSize = tamanho;
        texto.fontStyle = estilo;
        texto.color = Marfim;
        texto.alignment = TextAlignmentOptions.Center;
        texto.raycastTarget = false;
        texto.text = conteudo;
        return texto;
    }

    private static Image CriarImagem(RectTransform pai, string nome, Color cor)
    {
        Image imagem = NovoObjeto(pai, nome).gameObject.AddComponent<Image>();
        imagem.color = cor;
        return imagem;
    }

    private static RectTransform NovoObjeto(RectTransform pai, string nome)
    {
        var objeto = new GameObject(nome, typeof(RectTransform));
        objeto.layer = pai.gameObject.layer;
        RectTransform rect = (RectTransform)objeto.transform;
        rect.SetParent(pai, false);
        return rect;
    }

    private static void Posicionar(RectTransform rect, int x, int y, int largura, int altura)
    {
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(largura, altura);
    }

    private static void Esticar(RectTransform rect, int margemX = 0, int margemY = 0)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(margemX, margemY);
        rect.offsetMax = new Vector2(-margemX, -margemY);
    }
}
