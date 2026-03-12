using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeklikMovement : MonoBehaviour
{
    private KeklikStats stat;
    private Camera mainCam;

    void Awake()
    {
        stat = GetComponent<KeklikStats>();
        mainCam = Camera.main;
    }
    public IEnumerator RoamAround()
    {
        if (stat.Food < stat.MaxFood * 0.5f)
        {
            yield return StartCoroutine(FindFood());
        }
        if (stat.Water < stat.MaxWater * 0.6f)
        {
            yield return StartCoroutine(FindWater());
        }
        Vector2 randomDirection = new Vector2(Random.Range(-stat.VisionRange, stat.VisionRange), Random.Range(-stat.VisionRange, stat.VisionRange));
        Vector2 targetPosition = (Vector2)transform.position + randomDirection;

        targetPosition = ClampToScreenBounds(targetPosition); // Ensure the target position is within screen bounds

        // Move towards the target position
        yield return StartCoroutine(MoveToPosition(targetPosition));
        yield return new WaitForSeconds(Random.Range(0.1f, 1f)); // Wait before next roam
        StartCoroutine(RoamAround()); // Continue roaming
        yield break; // Stop the coroutine
    }
    IEnumerator MoveToPosition(Vector2 targetPosition)
    {
        Vector2 startPosition = transform.position;
        float distance = Vector2.Distance(startPosition, targetPosition);
        float duration = distance / Mathf.Max(stat.Speed, 0.001f); // Prevent division by zero

        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            transform.position = Vector2.Lerp(startPosition, targetPosition, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = targetPosition; // Ensure final position is set
    }
    Vector2 ClampToScreenBounds(Vector2 targetPosition)
    {
        Vector2 minBounds = mainCam.ViewportToWorldPoint(new Vector3(0, 0, mainCam.nearClipPlane));
        Vector2 maxBounds = mainCam.ViewportToWorldPoint(new Vector3(1, 1, mainCam.nearClipPlane));

        float clampedX = Mathf.Clamp(targetPosition.x, minBounds.x + transform.localScale.x, maxBounds.x - transform.localScale.x);
        float clampedY = Mathf.Clamp(targetPosition.y, minBounds.y + transform.localScale.y, maxBounds.y - transform.localScale.y);

        return new Vector2(clampedX, clampedY);
    }
    public IEnumerator FindWater()
    {
        if (this == null || gameObject == null)
            yield break;
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, stat.VisionRange);
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("Water"))
            {
                yield return StartCoroutine(MoveToPosition(hitCollider.transform.position));
                stat.Water = stat.MaxWater; // Reset thirst to max after drinking
                yield break; // Stop searching after finding water
            }
        }
        yield break; // Stop searching
    }
    public IEnumerator FindFood()
    {
        if (this == null || gameObject == null)
            yield break;
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, stat.VisionRange);
        foreach (var hitCollider in hitColliders)
        {
            if (this != null && gameObject != null && hitCollider != null && hitCollider.CompareTag("Fruit"))
            {
                yield return StartCoroutine(MoveToPosition(hitCollider.transform.position));
                Fruit fruit = hitCollider.GetComponent<Fruit>();
                if (fruit != null && fruit.Consume())
                {
                    stat.Food = Mathf.Min(stat.Food + fruit.NutritionValue, stat.MaxFood);
                    yield break; // Stop searching after finding food
                }
            }
        }
        yield break; // Stop searching
    }
}
