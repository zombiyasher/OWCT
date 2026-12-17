using JetBrains.Annotations;
using UnityEngine;

public class minigame : MonoBehaviour
{
    [SerializeField] Transform decoration;
    [SerializeField] Transform decorations;
    public decoration activedecoration;
    [SerializeField] GameObject player;
    [SerializeField] GameObject minigamecheckbutton;
    public void checkbuttonclicked()
    {
        activedecoration.checkminigame();
    }
    public void startgame()
    {
        for (int i = 0; i < decorations.childCount; i++)
        {
            Destroy(decorations.GetChild(i).gameObject);
        }
        int amount = Random.Range(3, 5);
        for (int i = 0; i < amount; i++)
        {
            Transform newdecoration = Instantiate(decoration, decorations);
            float size = Random.Range(0.8f, 1.5f);
            newdecoration.localScale = new Vector3 (size, size, size);
        }
    }
    public bool checkdecorations()
    {
        player.SetActive(true);
        gameObject.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        minigamecheckbutton.SetActive(false);
        for (int i = 0; i < decorations.childCount-1; i++)
        {
            if (decorations.GetChild(i).localScale.x < decorations.GetChild(i+1).localScale.x && decorations.GetChild(i).position.x > decorations.GetChild(i+1).position.x
            || decorations.GetChild(i+1).localScale.x < decorations.GetChild(i).localScale.x && decorations.GetChild(i+1).position.x > decorations.GetChild(i).position.x)
            {
                return false;
            }
        }
        return true;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startgame();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
