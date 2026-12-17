using TMPro;
using Unity.Mathematics;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public float time;
    [SerializeField] TMP_Text text;
    [SerializeField] GameObject winscreen;
    [SerializeField] GameObject losescreen;
    [SerializeField] Player player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        time-=Time.deltaTime;
        if (time <= 0)
        {
            time = 0;
            this.enabled = false;
            losescreen.SetActive(true);
            player.enabled = false;
        }
        text.text = math.floor(time / 60).ToString("0") + ":" + math.floor(time % 60).ToString("00");
    }
}
