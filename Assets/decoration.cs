using UnityEngine;

public class decoration : MonoBehaviour
{
    [SerializeField] minigame mg;
    public void checkminigame()
    {
        if (mg.checkdecorations())
        {
            Destroy (this);
        }
        else
        {
            gameObject.AddComponent<Rigidbody>();
            
        }
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "floor")
        {
            Destroy(gameObject);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
