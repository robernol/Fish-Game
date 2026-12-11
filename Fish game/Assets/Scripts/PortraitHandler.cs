using UnityEngine;

public class PortraitHandler : MonoBehaviour
{
    public Sprite[] portraits;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public Sprite GetSprite(int index)
    {
        return portraits[index];
    }
        
}
