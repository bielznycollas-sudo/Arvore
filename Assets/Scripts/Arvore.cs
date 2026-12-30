using System.Collections;
using UnityEngine;

public class Arvore : MonoBehaviour
{
    public float altura = 8f, raio = 0.25f;
    int golpes;
    Vector3 lado;
    bool caindo, noChao;

    public void Golpe(Vector3 ponto)
    {
        if (noChao) { if (++golpes >= 4) Cortar(); return; }
        if (caindo) return;

        Vector3 d = ponto - transform.position; d.y = 0;
        lado += d.normalized;          // soma os lados atingidos
        golpes++;

        // marca do corte
        var marca = Peca(PrimitiveType.Cube, ponto, Quaternion.LookRotation(d), new Vector3(raio, 0.06f, 0.05f));
        marca.GetComponent<Renderer>().material.color = new Color(0.85f, 0.68f, 0.42f);
        Destroy(marca.GetComponent<Collider>());
        marca.transform.SetParent(transform);

        if (golpes >= 6)
        {
            // cortes opostos se anulam: a queda fica imprevisível
            Vector2 r = Random.insideUnitCircle.normalized;
            StartCoroutine(Cair(lado.magnitude > 1f ? lado.normalized : new Vector3(r.x, 0, r.y)));
        }
    }

    GameObject Peca(PrimitiveType tipo, Vector3 pos, Quaternion rot, Vector3 escala)
    {
        var o = GameObject.CreatePrimitive(tipo);
        o.transform.SetPositionAndRotation(pos, rot);
        o.transform.localScale = escala;
        o.GetComponent<Renderer>().sharedMaterial = GetComponentInChildren<Renderer>().sharedMaterial;
        return o;
    }

    IEnumerator Cair(Vector3 dir)
    {
        caindo = true; golpes = 0;
        Peca(PrimitiveType.Cylinder, transform.position + Vector3.up * 0.3f, Quaternion.identity,
             new Vector3(raio * 2.1f, 0.3f, raio * 2.1f)).name = "Toco";

        Vector3 pivo = transform.position + dir * raio;
        Vector3 eixo = Vector3.Cross(Vector3.up, dir);
        float ang = 2f, vel = 0f;
        while (ang < 90f)
        {
            vel += 1.5f * 9.81f / altura * Mathf.Sin(ang * Mathf.Deg2Rad) * Mathf.Rad2Deg * Time.deltaTime;
            float passo = Mathf.Min(vel * Time.deltaTime, 90f - ang);
            transform.RotateAround(pivo, eixo, passo);
            ang += passo;
            yield return null;
        }
        float antes = 0f;
        for (float t = 0; t < 1f; t += Time.deltaTime / 0.45f)   // quique no chão
        {
            float a = Mathf.Sin(t * Mathf.PI) * 3f;
            transform.RotateAround(pivo, eixo, antes - a);
            antes = a;
            yield return null;
        }
        transform.RotateAround(pivo, eixo, antes);
        noChao = true;
    }

    void Cortar()
    {
        float c = altura / 3f;
        for (int i = 0; i < 3; i++)
        {
            var tora = Peca(PrimitiveType.Cylinder, transform.TransformPoint(0, (i + 0.5f) * c, 0),
                            transform.rotation, new Vector3(raio * 2, c * 0.48f, raio * 2));
            tora.AddComponent<Rigidbody>().mass = 40f;
            tora.AddComponent<Tora>();
        }
        Destroy(gameObject);
    }
}
