using UnityEngine;

public class ObjectsDropper : MonoBehaviour
{
    [SerializeField] FallingObjects presentPrefab;
    [SerializeField] FallingObjects coalPrefab;

    [Tooltip("Seconds between spawns")]
    [SerializeField, Min(0.1f)] float spawnInterval = 1f;
    [SerializeField, Min(0f)] float fallSpeed = 3f;

    [Tooltip("0 = only presents, 1 = only coal")]
    [SerializeField, Range(0f, 1f)] float coalChance = 0.3f;

    float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            Spawn();
        }

        foreach (Transform child in transform)
            child.GetComponent<FallingObjects>().fallSpeed = fallSpeed;
    }

    void Spawn()
    {
        FallingObjects prefab = Random.value < coalChance ? coalPrefab : presentPrefab;
        if (prefab == null)
        {
            Debug.LogWarning("ObjectsDropper: drag the Present and Coal prefabs into the Inspector.");
            return;
        }

        Camera cam = Camera.main;
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;
        Vector3 c = cam.transform.position;

        FallingObjects obj = Instantiate(prefab, transform);
        Vector2 half = obj.GetComponent<SpriteRenderer>().bounds.extents;

        float x = Random.Range(c.x - halfWidth + half.x, c.x + halfWidth - half.x);
        obj.transform.position = new Vector3(x, c.y + halfHeight + half.y, 0f);
        obj.fallSpeed = fallSpeed;
    }
}