using System.IO;
using System.Linq;
using UnityEditor;

static class ExportarPlacarWeb
{
    [MenuItem("Gaga Game/Exportar jogo e placar Web")]
    public static void Exportar()
    {
        var cenas = EditorBuildSettings.scenes.Where(cena => cena.enabled).Select(cena => cena.path).ToArray();
        var destino = Path.GetFullPath("Online/Game");
        Directory.CreateDirectory(destino);
        const string exemplos = "Assets/TextMesh Pro/Examples & Extras/Resources";
        const string foraDoBuild = "Assets/TextMesh Pro/Examples & Extras/RecursosDeExemplo";
        bool temExemplos = AssetDatabase.IsValidFolder(exemplos);
        if (temExemplos)
            MoverPasta(exemplos, foraDoBuild);

        var compressao = PlayerSettings.WebGL.compressionFormat;
        try
        {
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            BuildPipeline.BuildPlayer(cenas, destino, BuildTarget.WebGL, BuildOptions.None);
        }
        finally
        {
            PlayerSettings.WebGL.compressionFormat = compressao;
            if (temExemplos)
                MoverPasta(foraDoBuild, exemplos);
        }
    }

    private static void MoverPasta(string origem, string destino)
    {
        string erro = AssetDatabase.MoveAsset(origem, destino);
        if (!string.IsNullOrEmpty(erro))
            throw new IOException(erro);
    }
}