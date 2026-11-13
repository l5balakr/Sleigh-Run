using UnityEngine;
//Falling presents and coal

public class FallingObjects : MonoBehaviour
{
    [HideInInspector] public float fallSpeed = 4f;   // set by the spawner
    float halfHeight;

    void Start()
    {
        halfHeight = GetComponent<SpriteRenderer>().bounds.extents.y;
    }

    void Update()
    {
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        Camera cam = Camera.main;
        float bottom = cam.transform.position.y - cam.orthographicSize;
        if (transform.position.y + halfHeight < bottom)
            Destroy(gameObject);
    }
}