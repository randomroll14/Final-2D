using UnityEngine;

public class ExplosionScript : MonoBehaviour
{
    [SerializeField] private float clipLength;

    private void Update()
    {
        clipLength -= Time.deltaTime;
        if (clipLength < 0)
        {
            Destroy(gameObject);
        }
    }
}
