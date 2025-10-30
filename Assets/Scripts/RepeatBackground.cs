using UnityEngine;

public class RepeatBackground : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Vector3 startPos;
    private float repeateLength;
    void Start()
    {
        startPos = transform.position;
        repeateLength = GetComponent<BoxCollider>().size.x/2;
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.x < startPos.x - repeateLength)
        {
            transform.position = startPos;
        }
    }
}
