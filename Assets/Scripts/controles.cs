using UnityEngine;

public class controles : MonoBehaviour
{
    public Canvas canvas;
    public float tiempo;
    void Start()
    {

    }
    void Update()
    {
        tiempo += Time.deltaTime;
        if (tiempo >= 15f)
        {
            canvas.enabled = false;
        }
    }
}
