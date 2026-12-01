using UnityEngine;
using UnityEngine.InputSystem;

public class RayPush : MonoBehaviour
{
    public InputActionProperty shootAction;
    public float range = 50f;
    public float pushForce = 15f;

    void Update()
    {
        if (shootAction.action != null && shootAction.action.WasPressedThisFrame())
        {
            Shoot();
        }
    }

    void Shoot()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        Debug.DrawRay(ray.origin, ray.direction * range, Color.red, 0.5f);

        if (Physics.Raycast(ray, out RaycastHit hit, range))
        {
            if (hit.collider.CompareTag("Enemy"))
            {
                Rigidbody rb = hit.collider.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.AddForce(ray.direction * pushForce, ForceMode.Impulse);
                }
            }
        }
    }
}