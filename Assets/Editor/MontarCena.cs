using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class MontarCena
{
    static Material Mat(float r, float g, float b)
    {
        var m = new Material(Shader.Find("Standard")) { color = new Color(r, g, b) };
        m.SetFloat("_Glossiness", 0.1f);
        return m;
    }

    static Transform Peca(PrimitiveType t, Transform pai, Vector3 pos, Vector3 escala, Material m, bool colide = false)
    {
        var o = GameObject.CreatePrimitive(t);
        o.transform.SetParent(pai, false);
        o.transform.localPosition = pos;
        o.transform.localScale = escala;
        o.GetComponent<Renderer>().sharedMaterial = m;
        if (!colide) Object.DestroyImmediate(o.GetComponent<Collider>());
        return o.transform;
    }

    // Pre-Export Method da Unity Build Automation: MontarCena.Preparar
    public static void Preparar()
    {
        Montar();
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Floresta.unity", true) };
        PlayerSettings.productName = "Floresta";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.floresta.jogo");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        AssetDatabase.SaveAssets();
    }

    static void Montar()
    {
        var cena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        var sol = Object.FindAnyObjectByType<Light>();
        sol.color = new Color(1f, 0.85f, 0.62f);
        sol.intensity = 1.5f;
        sol.shadows = LightShadows.Soft;
        sol.transform.rotation = Quaternion.Euler(28, -35, 0);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.6f, 0.68f, 0.65f);
        RenderSettings.fogDensity = 0.025f;

        Material casca = Mat(0.27f, 0.17f, 0.1f), folha = Mat(0.12f, 0.3f, 0.13f),
                 chao = Mat(0.2f, 0.25f, 0.11f), metal = Mat(0.55f, 0.57f, 0.6f);

        Peca(PrimitiveType.Plane, null, Vector3.zero, new Vector3(10, 1, 10), chao, true);

        Random.InitState(7);
        for (int i = 0; i < 90; i++)
        {
            var p = new Vector3(Random.Range(-40f, 40f), 0, Random.Range(-40f, 40f));
            if (p.magnitude < 5) continue;
            var a = new GameObject("Arvore").AddComponent<Arvore>();
            a.transform.position = p;
            a.altura = Random.Range(6f, 10f);
            a.raio = Random.Range(0.2f, 0.32f);
            Peca(PrimitiveType.Cylinder, a.transform, Vector3.up * a.altura / 2,
                 new Vector3(a.raio * 2, a.altura / 2, a.raio * 2), casca, true);
            for (int j = 0; j < 5; j++)
                Peca(PrimitiveType.Sphere, a.transform, Vector3.up * (a.altura * (0.55f + j * 0.12f)),
                     new Vector3(3.2f - j * 0.55f, 1.1f, 3.2f - j * 0.55f), folha);
        }

        var obj = new GameObject("Jogador");
        obj.transform.position = Vector3.up;
        var jog = obj.AddComponent<Jogador>();   // cria o CharacterController junto
        var cam = Camera.main;
        cam.nearClipPlane = 0.1f;
        cam.transform.SetParent(obj.transform, false);
        cam.transform.localPosition = Vector3.up * 0.7f;
        cam.transform.localRotation = Quaternion.identity;

        var machado = new GameObject("Machado").transform;
        machado.SetParent(cam.transform, false);
        machado.localPosition = new Vector3(0.35f, -0.35f, 0.6f);
        Peca(PrimitiveType.Cylinder, machado, Vector3.up * 0.15f, new Vector3(0.04f, 0.25f, 0.04f), casca);
        Peca(PrimitiveType.Cube, machado, new Vector3(0, 0.36f, 0.06f), new Vector3(0.03f, 0.1f, 0.16f), metal);

        jog.cam = cam.transform;
        jog.machado = machado;
        jog.matCorda = Mat(0.65f, 0.52f, 0.3f);
        EditorSceneManager.SaveScene(cena, "Assets/Floresta.unity");
    }
}
