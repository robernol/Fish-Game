using System.Collections;
using UnityEngine;

public class Day0Part2Controller : MonoBehaviour
{
    public GameObject dialoguePrefab1, dialoguePrefab2;
    GameObject t1, t2;
    public Player controller;
    public SpriteRenderer seline;
    void Start()
    {
        controller.enabled = false;
        StartCoroutine(StartDialogue());
    }

    IEnumerator StartDialogue()
    {
        yield return new WaitForSeconds(1.5f);
        t1 = Instantiate(dialoguePrefab1, Vector3.zero, Quaternion.identity);
        yield return new WaitUntil(() => t1 == null);
        yield return new WaitForSeconds(0.1f);

        while(!Input.anyKeyDown)
        {
            yield return null;
        }
        seline.flipX = true;
        StartCoroutine(StartDialogue2());

    }

    IEnumerator StartDialogue2()
    {
        t2 = Instantiate(dialoguePrefab2, Vector3.zero, Quaternion.identity);
        yield return new WaitUntil(() => t2 == null);
        controller.enabled = true;

    }
}
