using UnityEditor;
using UnityEditor.Build.Reporting;
using System.IO;
public static class PrismWeb {
    [MenuItem("Prism/Build for GitHub Pages")]
    public static void Build(){
        if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.WebGL)
            throw new System.InvalidOperationException("Switch to Web in Build Profiles first.");
        PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback=true;
        PlayerSettings.WebGL.nameFilesAsHashes=false;
        PlayerSettings.WebGL.threadsSupport=false;
        const string folder="Builds/Starlight";
        var result=BuildPipeline.BuildPlayer(new[]{"Assets/Scenes/Prism.unity"},folder,BuildTarget.WebGL,BuildOptions.None);
        if(result.summary.result!=BuildResult.Succeeded)throw new System.Exception("Web build failed");
        Directory.CreateDirectory("docs/Build");
        foreach(var path in Directory.GetFiles(folder+"/Build"))
            File.Copy(path,"docs/Build/"+Path.GetFileName(path),true);
        File.WriteAllText("docs/.nojekyll","");
    }
}
