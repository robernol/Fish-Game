using UnityEngine;
using TMPro;
using System.Collections;

public class Fishing : MonoBehaviour
{
    public TMP_Text fishText;
    public FishingController controller;
    public Sprite[] sprites;
    public Sprite specialCatch;
    Sprite[] weighted;

    public int[] weight;
    public bool HasSpecialCatch;
    float timer;
    public int catchCounter;
    void Start()
    {
        catchCounter = 0;
        int x = 0;
        for (int l = 0; l < weight.Length; l++)
        {
            x += weight[l];
        }

        weighted = new Sprite[x];
        int z = 0;
        for (int i = 0; i < sprites.Length; i++)
        {
            for (int j = 0; j < weight[i]; j++)
            {
                weighted[z] = sprites[i];
                z++;
            }
        }

    }

    void Update()
    {
        if (Time.time > timer)
        {
            fishText.enabled = false;
            GetComponent<SpriteRenderer>().enabled = false;
        }
    }

    public void CatchFish()
    {
        if (HasSpecialCatch && (catchCounter == 2))
        {
            fishText.enabled = true;
            GetComponent<SpriteRenderer>().enabled = true;

            GetComponent<SpriteRenderer>().sprite = specialCatch;
            fishText.text = specialCatch.name;

            
            StartCoroutine(PauseForDialogue(0, true));

            catchCounter++;
            timer = Time.time + 2;
        }
        else
        {
            fishText.enabled = true;
            GetComponent<SpriteRenderer>().enabled = true;

            int fish = Random.Range(0, weighted.Length);

            if (weighted[fish].name == "Anchovy")
            {
                controller.returnScene = "Day0Cutscene";
            }

            GetComponent<SpriteRenderer>().sprite = weighted[fish];
            fishText.text = weighted[fish].name;

            StartCoroutine(PauseForDialogue(fish, false));

            catchCounter++;
            timer = Time.time + 2;
        }
    }

    IEnumerator PauseForDialogue(int fish, bool special)
    {
        controller.canMove = false;
        float t = Time.time + 2;
        yield return new WaitUntil(() => Time.time > t);

        GameObject temp;

        if (special) { temp = FishCollectionHandler.instance.IndexFish(specialCatch); }

        else { temp = FishCollectionHandler.instance.IndexFish(weighted[fish]); }
        

        yield return new WaitUntil(() => temp == null);
        controller.canMove = true;
    }
}
