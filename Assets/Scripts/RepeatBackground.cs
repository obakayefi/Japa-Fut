using UnityEngine;

public class RepeatBackground : MonoBehaviour
{
    private Vector3 startPosition;
    private float repeatWidth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosition = transform.position;
        repeatWidth = GetComponent<BoxCollider>().size.x / 2;
        // Debug.Log(GetComponent<BoxCollider>().size.x.ToString() + ": background size");
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log("Start Position: " + startPosition.x);
        // Debug.Log("Transform Position: " + transform.position.x);
        if (transform.position.x < 0)
        {
            transform.position = startPosition;
            // Debug.Log("Repeat background");
            GameManager.Instance.AddScore();
        }
    }

}
