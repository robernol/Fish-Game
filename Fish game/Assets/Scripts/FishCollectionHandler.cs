using System;
using UnityEngine;

public class FishCollectionHandler : MonoBehaviour
{
    public static FishCollectionHandler instance {  get; private set; }
    public int day, fed1, fed2, fed3, fed4, fed5;
    public Sprite[] fish;
    public GameObject[] fishDialogue;
    public bool[] caught;
    public bool[] fed;
    private void Awake()
    {
        if ((instance != null) && (instance != this))
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public GameObject IndexFish(Sprite f)
    {
        int x = Array.IndexOf(fish, f);
        if (!caught[x])
        {
            caught[x] = true;
            if (fishDialogue[x] != null)
            {
                GameObject r = GameObject.Instantiate(fishDialogue[x], Vector3.zero, Quaternion.identity);
                return r;
            }
        }
        return null;
    }
}
