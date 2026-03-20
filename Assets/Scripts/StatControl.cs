using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class StatControl : MonoBehaviour
{
    public static int coinCount=0;
    public TextMeshProUGUI score;
    public TextMeshProUGUI distance;
    public Transform player;
    float startPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosition = player.position.z;
    }

    // Update is called once per frame
    void Update()
    {
        
        score.text=coinCount.ToString();
        distance.text="Distance : "+(player.position.z-startPosition).ToString("F3");
    }
}
