using UnityEngine;

public class ExplosionScript : MonoBehaviour
{
    [SerializeField] private float vfxLength;
    [SerializeField] private GameObject _audioPrefab;
    [SerializeField] private AudioClip explosionSFX;

    private void Start()
    {
        GameObject newAudioPrefab = Instantiate(_audioPrefab, transform.position, Quaternion.identity);
        newAudioPrefab.GetComponent<TimedDestroy>().length = newAudioPrefab.GetComponent<AudioSource>().clip.length;
        newAudioPrefab.GetComponent<AudioSource>().Play();
    }
    private void Update()
    {
        vfxLength -= Time.deltaTime;
        if (vfxLength < 0)
        {
            Destroy(gameObject);
        }
    }
}
