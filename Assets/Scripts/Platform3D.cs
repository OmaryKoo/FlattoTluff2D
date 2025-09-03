using UnityEngine;

public class Platform3D : MonoBehaviour
{
    private bool stepped = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (!stepped && collision.collider.CompareTag("Player"))
        {
            stepped = true;
            GameManager.instance.AddScore(10);
        }
    }
}
