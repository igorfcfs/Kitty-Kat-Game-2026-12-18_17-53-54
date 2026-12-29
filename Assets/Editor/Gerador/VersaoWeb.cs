using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Versão para navegador, uma página só para computador e celular (Assets/WebGLTemplates/KittyKat).
/// Gera o jogo duas vezes, porque cada aparelho lê um tipo de imagem: ASTC no celular, DXT no computador.
/// A página escolhe qual baixar. Tudo sai em Builds/Web, pronto para enviar à Vercel.
/// </summary>
public static class VersaoWeb
{
    const string Saida = "Builds/Web", SaidaCelular = "Builds/WebCelular", Guardado = "Library/KittyKatWebCelular";

    [MenuItem("Kitty Kat/Navegador/Gerar versão web (computador e celular)")]
    public static void Gerar()
    {
        bool ok = false;
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            Debug.LogError("[Web] Falta o Web Build Support: Unity Hub > Installs > engrenagem > Add modules > Web Build Support.");
        else
        {
            Configurar();
            // o de computador por último: é ele que fica configurado nas imagens
            ok = Construir(WebGLTextureSubtarget.ASTC, SaidaCelular);
            if (ok) Guardar();
            ok = ok && Construir(WebGLTextureSubtarget.DXT, Saida);
            if (ok) Juntar();
        }
        if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        else if (ok) EditorUtility.RevealInFinder(Saida + "/index.html");
    }

    static void Configurar()
    {
        PlayerSettings.WebGL.template = "PROJECT:KittyKat";
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
        PlayerSettings.WebGL.decompressionFallback = false; // o vercel.json manda o cabeçalho certo
        PlayerSettings.WebGL.nameFilesAsHashes = true;      // versão nova, nome novo: o navegador nunca usa arquivo velho
        PlayerSettings.WebGL.dataCaching = true;
        PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.WebGL, Il2CppCodeGeneration.OptimizeSize);
        EditorUserBuildSettings.SetPlatformSettings("WebGL", "CodeOptimization", "DiskSizeLTO");

        // a música inteira descomprimida ocuparia dezenas de MB na memória do celular
        foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/Audio" }))
        {
            var imp = (AudioImporter)AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid));
            var s = imp.GetOverrideSampleSettings("WebGL");
            if (imp.ContainsSampleSettingsOverride("WebGL") && s.loadType == AudioClipLoadType.CompressedInMemory) continue;
            s.loadType = AudioClipLoadType.CompressedInMemory;
            s.compressionFormat = AudioCompressionFormat.AAC;
            s.quality = 0.5f;
            imp.SetOverrideSampleSettings("WebGL", s);
            imp.SaveAndReimport();
        }
        AssetDatabase.SaveAssets();
    }

    static void Imagens(bool celular)
    {
        int semCompressao = 0;
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Sprites" }))
            {
                string caminho = AssetDatabase.GUIDToAssetPath(guid);
                if (!(AssetImporter.GetAtPath(caminho) is TextureImporter imp)) continue;
                imp.GetSourceTextureWidthAndHeight(out int w, out int h);
                bool alfa = imp.DoesSourceTextureHaveAlpha();
                // a Kat (raiz de Sprites), os botões e a interface ficam mais nítidos; o resto baixa mais rápido
                string nome = Path.GetFileName(caminho), dir = Path.GetDirectoryName(caminho).Replace('\\', '/');
                bool nitido = dir == "Assets/Sprites" || dir.EndsWith("/Toque") || nome.StartsWith("ui_") || nome.StartsWith("retrato");
                TextureImporterFormat formato;
                if (celular) formato = nitido ? TextureImporterFormat.ASTC_6x6 : TextureImporterFormat.ASTC_8x8;
                else if (w % 4 == 0 && h % 4 == 0) formato = alfa ? TextureImporterFormat.DXT5Crunched : TextureImporterFormat.DXT1Crunched;
                else { formato = alfa ? TextureImporterFormat.RGBA32 : TextureImporterFormat.RGB24; semCompressao++; } // DXT só aceita lados múltiplos de 4

                var p = imp.GetPlatformTextureSettings("WebGL");
                int qualidade = celular ? 50 : 85, maximo = imp.GetDefaultPlatformTextureSettings().maxTextureSize;
                if (p.overridden && p.format == formato && p.compressionQuality == qualidade && p.maxTextureSize == maximo) continue;
                p.overridden = true;
                p.format = formato;
                p.compressionQuality = qualidade;
                p.maxTextureSize = maximo;
                imp.SetPlatformTextureSettings(p);
                imp.SaveAndReimport();
            }
        }
        finally { AssetDatabase.StopAssetEditing(); }
        if (!celular) Debug.Log($"[Web] Imagens sem compressão no computador (lado que não é múltiplo de 4): {semCompressao}");
    }

    static bool Construir(WebGLTextureSubtarget tipo, string pasta)
    {
        Imagens(tipo == WebGLTextureSubtarget.ASTC);
        EditorUserBuildSettings.webGLBuildSubtarget = tipo;
        if (Directory.Exists(pasta)) Directory.Delete(pasta, true);
        Directory.CreateDirectory(pasta);
        var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(c => c.enabled).Select(c => c.path).ToArray(),
            locationPathName = pasta,
            target = BuildTarget.WebGL,
            targetGroup = BuildTargetGroup.WebGL,
            subtarget = (int)tipo,
        });
        bool ok = r.summary.result == BuildResult.Succeeded;
        string msg = $"[Web] {tipo}: {r.summary.result}, {r.summary.totalSize / 1048576} MB, {r.summary.totalErrors} erros, {pasta}";
        if (ok) Debug.Log(msg); else Debug.LogError(msg);
        return ok;
    }

    /// <summary>Guarda a versão de celular fora de Builds: a pasta dela já sumiu durante o segundo build.</summary>
    static void Guardar()
    {
        if (Directory.Exists(Guardado)) Directory.Delete(Guardado, true);
        FileUtil.CopyFileOrDirectory(SaidaCelular, Guardado);
    }

    /// <summary>Põe a versão de celular junto da de computador e conta à página os nomes dos arquivos.</summary>
    static void Juntar()
    {
        // o nome é o hash do conteúdo: arquivo de mesmo nome é igual nas duas versões e vai uma vez só (limite de 100 MB da Vercel)
        foreach (var f in Directory.GetFiles(Guardado + "/Build"))
        {
            string destino = Saida + "/Build/" + Path.GetFileName(f);
            if (!File.Exists(destino)) File.Copy(f, destino);
        }
        string dados = Regex.Match(File.ReadAllText(Guardado + "/index.html"), @"var PC = (\{.*?\});").Groups[1].Value;
        if (dados == "") throw new BuildFailedException("[Web] Não achei os nomes dos arquivos na página da versão de celular.");
        const string lugar = "var CELULAR = null; /*CELULAR*/";
        string pagina = File.ReadAllText(Saida + "/index.html");
        if (!pagina.Contains(lugar)) throw new BuildFailedException("[Web] A página não tem o lugar da versão de celular.");
        File.WriteAllText(Saida + "/index.html", pagina.Replace(lugar, "var CELULAR = " + dados + ";"));
        File.Copy("Tools/web/vercel.json", Saida + "/vercel.json", true);
        foreach (var f in Directory.GetFiles(Saida, "*", SearchOption.AllDirectories))
            Debug.Log($"[Web] {new FileInfo(f).Length / 1024,8} KB  {f}");
        long total = Directory.GetFiles(Saida, "*", SearchOption.AllDirectories).Sum(f => new FileInfo(f).Length);
        if (total >= 100000000) Debug.LogWarning($"[Web] {total} bytes: passa do limite de 100 MB por envio da Vercel (plano Hobby).");
        Debug.Log("[Web] Pronto: " + Path.GetFullPath(Saida));
    }
}
