using TMPro;
using UnityEngine;

public class DisplayName : MonoBehaviour
{
    public TMP_Text playerName;
    void Start()
    {
        playerName.text = PlayerName.Name;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
