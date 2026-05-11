using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class BoatLandingZone : MonoBehaviour
{
    [Header("Plane Filter")]
    [SerializeField] private string planeTag = "Player";

    [Header("Điều kiện hạ cánh")]
    [SerializeField, Range(0f, 30f)] private float maxLandingSpeed = 7f;
    [SerializeField, Range(0f, 45f)] private float maxLandingAngle = 12f;

    [Header("Events")]
    public UnityEvent<Collider2D> onLandingApproved;
    public UnityEvent<Collider2D> onLandingFailed;

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(planeTag)) return;

        var rb = other.attachedRigidbody;
        if (rb == null) return;

        float speed = rb.linearVelocity.magnitude;
        float landingAngle = transform.eulerAngles.z;
        float angleDelta = Mathf.Abs(Mathf.DeltaAngle(rb.rotation, landingAngle));

        bool ok = speed <= maxLandingSpeed && angleDelta <= maxLandingAngle;
        if (ok)
        {
            onLandingApproved?.Invoke(other);
        }
        else
        {
            onLandingFailed?.Invoke(other);
        }
    }
}
