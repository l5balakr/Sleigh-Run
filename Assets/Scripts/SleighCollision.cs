// SleighCollision.cs


using UnityEngine;

public class SleighCollision : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        GameManager gm = GameManager.Instance;

        // Do not process collisions outside an active round.
        if (gm == null || !gm.IsPlaying)
            return;

        // Ignore inactive objects.
        if (!other.gameObject.activeInHierarchy)
            return;

        // Identify the object using its tag.
        switch (other.tag)
        {
            case "Present":
                gm.PresentCaught();

                Debug.Log(
                    "Score: " + gm.Score +
                    " | Progress: " + gm.Progress +
                    " | Level: " + gm.Level
                );
                break;

            case "Coal":
                Debug.Log("Coal hit!");
                gm.CoalHit();
                break;

            case "GoldenPresent":
                Debug.Log("Golden present caught!");
                gm.GoldenPresentCaught();
                break;

            case "CandyCane":
                Debug.Log("Candy cane caught!");
                gm.CandyCaneCaught();
                break;

            case "Snowball":
                Debug.Log("Snowball hit!");
                gm.SnowballHit();
                break;

            default:
                // Ignore other colliders.
                return;
        }

        // Immediately prevent another collision.
        other.gameObject.SetActive(false);

        // Remove the collected object.
        Destroy(other.gameObject);
    }
}
