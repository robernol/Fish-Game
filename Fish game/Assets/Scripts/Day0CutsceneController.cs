using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Day0CutsceneController : MonoBehaviour
{
    public SpriteRenderer fadeScreen, CG1, CG2;
    public GameObject dialoguePrefab1, dialoguePrefab2, dialoguePrefab3, dialoguePrefab4;
    GameObject t1, t2, t3, t4;
    float timer;

    void Start()
    {
        t1 = Instantiate(dialoguePrefab1, Vector3.zero, Quaternion.identity);
        StartCoroutine(StartFade());
    }

    IEnumerator StartFade()
    {
        yield return new WaitUntil(() => t1 == null);
        yield return new WaitForSeconds(1f);

        timer = Time.time + 3;
        StartCoroutine(FadeOut());

    }

    IEnumerator FadeOut()
    {
        while (Time.time < timer)
        {
            float d = (timer - Time.time) / 3;
            Color c = fadeScreen.color;
            c.a = d;
            fadeScreen.color = c;
            yield return null;
        }

        yield return new WaitForSeconds(1f);

        t2 = Instantiate(dialoguePrefab2, Vector3.zero, Quaternion.identity);
        yield return new WaitUntil(() => t2 == null);

        timer = Time.time + 1;

        StartCoroutine(FadeIn());

    }

    IEnumerator FadeIn()
    {
        while (Time.time < timer)
        {
            float d = 1 - ((timer - Time.time));
            Color c = fadeScreen.color;
            c.a = d;
            fadeScreen.color = c;
            yield return null;
        }
        Color cFull = fadeScreen.color;
        cFull.a = 1;
        fadeScreen.color = cFull;
        CG1.enabled = false;
        yield return new WaitForSeconds(1f);

        t3 = Instantiate(dialoguePrefab3, Vector3.zero, Quaternion.identity);
        yield return new WaitUntil(() => t3 == null);

        yield return new WaitForSeconds(1f);

        timer = Time.time + 3;
        StartCoroutine(FadeOut2());
    }

    IEnumerator FadeOut2()
    {
        while (Time.time < timer)
        {
            float d = (timer - Time.time) / 3;
            Color c = fadeScreen.color;
            c.a = d;
            fadeScreen.color = c;
            yield return null;
        }

        yield return new WaitForSeconds(1f);

        t4 = Instantiate(dialoguePrefab4, Vector3.zero, Quaternion.identity);
        yield return new WaitUntil(() => t4 == null);

        timer = Time.time + 1;
        StartCoroutine(FadeIn2());

    }

    IEnumerator FadeIn2()
    {
        while (Time.time < timer)
        {
            float d = 1 - ((timer - Time.time));
            Color c = fadeScreen.color;
            c.a = d;
            fadeScreen.color = c;
            yield return null;
        }
        Color cFull = fadeScreen.color;
        cFull.a = 1;
        fadeScreen.color = cFull;

        SceneManager.LoadScene("Day0Part2");
    }
}
