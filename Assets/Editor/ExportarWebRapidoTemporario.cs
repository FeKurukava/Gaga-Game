using UnityEditor;
using UnityEditor.WebGL;
using UnityEngine;

static class ExportarWebRapidoTemporario
{
    [MenuItem("Gaga Game/Exportar Web com compilacao rapida")]
    static void Exportar()
    {
        var anterior = UserBuildSettings.codeOptimization;
        try
        {
            UserBuildSettings.codeOptimization = WasmCodeOptimization.BuildTimes;
            Debug.Log("EXPORTACAO WEB RAPIDA: " + UserBuildSettings.codeOptimization);
            ExportarPlacarWeb.Exportar();
        }
        finally
        {
            UserBuildSettings.codeOptimization = anterior;
            Debug.Log("CONFIGURACAO WEB RESTAURADA: " + UserBuildSettings.codeOptimization);
        }
    }
}