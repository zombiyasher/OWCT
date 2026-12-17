using UnityEngine;

public class TimeBuff : MonoBehaviour
{
    [SerializeField] Timer timer;
    [SerializeField] float[] variants;
    public void Use()
    {
        float time = variants[Random.Range(0, variants.Length)];
        timer.time += time;
        Destroy(gameObject);
        Debug.Log(time);
    }
}
