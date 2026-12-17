using UnityEngine;

public class decorationdrag : MonoBehaviour
{
    private bool isdragging;
    public void OnMouseDown()
    {
        isdragging = true;
        GetComponent<Rigidbody2D>().linearVelocity = Vector3.zero;
        GetComponent<Rigidbody2D>().isKinematic = true;
    }
    void OnMouseUp()
    {
        isdragging = false;
        GetComponent<Rigidbody2D>().isKinematic = false;
    }
    public void OnMouseDrag()
    {
        Vector2 mouseposition = Camera.allCameras[0].ScreenToWorldPoint(Input.mousePosition) - transform.position;
        transform.Translate(mouseposition);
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
