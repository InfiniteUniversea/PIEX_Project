using UnityEngine;
using UnityEngine.InputSystem;

public class Blast : MonoBehaviour
{
    public float radius = 30f;
    public float force = 25f;

    public void DoBlast()
    {
        foreach (var c in Physics.OverlapSphere(transform.position, radius))
        {
            var rb = c.attachedRigidbody;
            if (rb != null && rb.gameObject != gameObject)
                rb.AddExplosionForce(force, transform.position, radius, 1f, ForceMode.Impulse);
        }
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            DoBlast();
    }
}