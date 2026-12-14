using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Day0EndController : MonoBehaviour
{
    public GameObject dialoguePrefab1, dialoguePrefab2;
    GameObject t1, t2;
    public SpriteRenderer fadeScreen;
    float timer;
    void Start()
    {
        StartCoroutine(StartDialogue());
    }

    IEnumerator StartDialogue()
    {
        yield return new WaitForSeconds(1.5f);
        t1 = Instantiate(dialoguePrefab1, Vector3.zero, Quaternion.identity);
        yield return new WaitUntil(() => t1 == null);

        timer = Time.time + 3;
        StartCoroutine(FadeOut());
    }

    IEnumerator FadeOut()
    {
        while (Time.time < timer)
        {
            float d = 1 - ((timer - Time.time) / 3);
            Color c = fadeScreen.color;
            c.a = d;
            fadeScreen.color = c;
            yield return null;
        }
        Color cFull = fadeScreen.color;
        cFull.a = 1;
        fadeScreen.color = cFull;
        

        yield return new WaitForSeconds(1f);

        timer = Time.time + 3;

        StartCoroutine(FadeIn());

    }

    IEnumerator FadeIn()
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

        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene("Day1");
    }
}
