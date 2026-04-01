using UnityEngine;
using UnityEngine.InputSystem;

public class TestSpray : MonoBehaviour
{
    private ParticleSystem ps;
    public Transform sprayPoint;
    public float distance = 10f;
    public float sprayRadius = 2.0f;

    void Start()
    {
        ps = GetComponent<ParticleSystem>();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.kKey.isPressed)
        {
            if (!ps.isPlaying)
                ps.Play();

            RaycastHit hit;
            if (Physics.SphereCast(sprayPoint.position, sprayRadius, sprayPoint.forward, out hit, distance))
            {
                Debug.Log("Hit: " + hit.collider.name);

                if (hit.collider.CompareTag("Fire"))
                {
                    TargetTestFire fire = hit.collider.GetComponent<TargetTestFire>();
                    if (fire != null)
                    {
                        fire.ReduceFire();
                    }
                }
            }
        }
        else
        {
            if (ps.isPlaying)
                ps.Stop();
        }
    }
}