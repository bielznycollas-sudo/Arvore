using System.Collections;
using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(CharacterController))]
public class Jogador : MonoBehaviour
{
    public Transform cam, machado;
    public Material matCorda;
    CharacterController cc;
    LineRenderer linha;
    Rigidbody carga, arrastada;
    float pitch, proximoGolpe, quedaY;
    readonly Dictionary<int, Vector2> inicios = new Dictionary<int, Vector2>();

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        Application.targetFrameRate = 60;
        QualitySettings.shadows = ShadowQuality.All;
        QualitySettings.shadowDistance = 40f;
        linha = gameObject.AddComponent<LineRenderer>();
        linha.sharedMaterial = matCorda;
        linha.widthMultiplier = 0.04f;
    }

    // botões em coordenadas de tela (origem embaixo)
    Rect Botao(int i)
    {
        float s = Screen.height * 0.17f;
        return new Rect(Screen.width - s * 1.2f, s * 0.3f + i * s * 1.15f, s, s);
    }

    void Update()
    {
        Vector2 mover = Vector2.zero, olhar = Vector2.zero;
        bool bater = false, pegar = false, corda = false;
        foreach (Touch t in Input.touches)
        {
            if (t.phase == TouchPhase.Began) inicios[t.fingerId] = t.position;
            if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) continue;
            Vector2 ini;
            if (!inicios.TryGetValue(t.fingerId, out ini)) continue;
            bool novo = t.phase == TouchPhase.Began;
            if (Botao(0).Contains(ini)) bater = true;
            else if (Botao(1).Contains(ini)) pegar |= novo;
            else if (Botao(2).Contains(ini)) corda |= novo;
            else if (ini.x < Screen.width / 2f)
                mover = Vector2.ClampMagnitude((t.position - ini) / (Screen.height * 0.15f), 1);
            else olhar += t.deltaPosition;
        }

        float sens = 150f / Screen.height;
        transform.Rotate(0, olhar.x * sens, 0);
        pitch = Mathf.Clamp(pitch - olhar.y * sens, -80, 80);
        cam.localRotation = Quaternion.Euler(pitch, 0, 0);

        float vel = carga ? 1.8f : arrastada ? 2.2f : 4f;   // peso deixa lento
        quedaY = cc.isGrounded ? -2f : quedaY - 9.81f * Time.deltaTime;
        cc.Move((transform.TransformDirection(mover.x, 0, mover.y) * vel + Vector3.up * quedaY) * Time.deltaTime);

        if (bater && !carga && Time.time >= proximoGolpe)
        {
            proximoGolpe = Time.time + 0.7f;
            StartCoroutine(Golpear());
        }
        if (pegar) Pegar();
        if (corda) arrastada = arrastada ? null : MirarTora();

        linha.enabled = arrastada;
        if (arrastada)
        {
            linha.SetPosition(0, cam.position + Vector3.down * 0.6f);
            linha.SetPosition(1, arrastada.position);
        }
    }

    void FixedUpdate()
    {
        if (!arrastada) return;
        Vector3 d = transform.position - arrastada.position;
        if (d.magnitude > 2.5f)
            arrastada.AddForce(d.normalized * (d.magnitude - 2.5f) * 20f - arrastada.linearVelocity * 4f, ForceMode.Acceleration);
    }

    IEnumerator Golpear()
    {
        for (float t = 0; t < 1f; t += Time.deltaTime / 0.25f)
        {
            machado.localRotation = Quaternion.Euler(Mathf.Lerp(-40, 70, t * t), 0, 0);
            yield return null;
        }
        if (Physics.Raycast(cam.position, cam.forward, out var hit, 2.8f))
        {
            var a = hit.collider.GetComponentInParent<Arvore>();
            if (a) a.Golpe(hit.point);
        }
        machado.localRotation = Quaternion.identity;
    }

    Rigidbody MirarTora()
    {
        if (Physics.Raycast(cam.position, cam.forward, out var hit, 3f) && hit.collider.GetComponent<Tora>())
            return hit.rigidbody;
        return null;
    }

    void Pegar()
    {
        if (carga)
        {
            carga.transform.SetParent(null);
            carga.GetComponent<Collider>().enabled = true;
            carga.isKinematic = false;
            carga = null;
        }
        else if ((carga = MirarTora()))
        {
            if (arrastada == carga) arrastada = null;
            carga.isKinematic = true;
            carga.GetComponent<Collider>().enabled = false;
            carga.transform.SetParent(cam);
            carga.transform.localPosition = new Vector3(0, -0.55f, 1.1f);
            carga.transform.localRotation = Quaternion.Euler(0, 0, 90);
        }
        machado.gameObject.SetActive(!carga);
    }

    void OnGUI()
    {
        GUI.skin.box.fontSize = Screen.height / 35;
        GUI.skin.box.alignment = TextAnchor.MiddleCenter;
        string[] nomes = { "MACHADO", carga ? "SOLTAR" : "PEGAR", "CORDA" };
        for (int i = 0; i < 3; i++)
        {
            Rect r = Botao(i);
            GUI.Box(new Rect(r.x, Screen.height - r.yMax, r.width, r.height), nomes[i]);
        }
        GUI.Label(new Rect(Screen.width / 2f - 5, Screen.height / 2f - 10, 20, 20), "+");
    }
}
