using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class IntroController : MonoBehaviour
{
    public SpriteRenderer fadeScreen, CG1, CG2, CG3;
    public GameObject dialoguePrefab1, dialoguePrefab2, dialoguePrefab3;
    GameObject t1, t2, t3;
    float timer;
    void Start()
    {
        t1 = Instantiate(dialoguePrefab1, Vector3.zero, Quaternion.identity);
        StartCoroutine(StartFade());
    }

    IEnumerator StartFade()
    {
        yield return new WaitUntil(() => t1 == null);

        timer = Time.time + 2;
        StartCoroutine(FadeOut());

    }

    IEnumerator FadeOut()
    {
        while (Time.time < timer)
        {
            float d = (timer - Time.time) / 2;
            Color c = fadeScreen.color;
            c.a = d;
            fadeScreen.color = c;
            yield return null;
        }

        fadeScreen.enabled = false;
        yield return new WaitForSeconds(1f);
        timer = Time.time + 1;
        StartCoroutine(FadeOut1());

    }

    IEnumerator FadeOut1()
    {
        while (Time.time < timer)
        {
            float d = (timer - Time.time);
            Color c = CG1.color;
            c.a = d;
            CG1.color = c;
            yield return null;
        }

        CG1.enabled = false;
        yield return new WaitForSeconds(1f);
        t2 = Instantiate(dialoguePrefab2, Vector3.zero, Quaternion.identity);
        yield return new WaitUntil(() => t2 == null);
        timer = Time.time + 1;
        StartCoroutine(FadeOut2());
    }

    IEnumerator FadeOut2()
    {
        while (Time.time < timer)
        {
            float d = (timer - Time.time);
            Color c = CG2.color;
            c.a = d;
            CG2.color = c;
            yield return null;
        }

        CG2.enabled = false;
        yield return new WaitForSeconds(1f);
        timer = Time.time + 1;
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        while (Time.time < timer)
        {
            float d = 1 - (timer - Time.time);
            Color c = CG3.color;
            c.a = d;
            CG3.color = c;
            yield return null;
        }

        yield return new WaitForSeconds(1f);
        t3 = Instantiate(dialoguePrefab3, Vector3.zero, Quaternion.identity);
        yield return new WaitUntil(() => t3 == null);
        fadeScreen.enabled = true;
        timer = Time.time + 4;
        StartCoroutine(FadeIn2());

    }

    IEnumerator FadeIn2()
    {
        while (Time.time < timer)
        {
            float d = 1 -((timer - Time.time) / 4);
            Color c = fadeScreen.color;
            c.a = d;
            fadeScreen.color = c;
            yield return null;
        }

        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene("Day0Opening");

    }
}


