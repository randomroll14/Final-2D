using UnityEngine;

public class ExplosionScript : MonoBehaviour
{
    [SerializeField] private float vfxLength;
    [SerializeField] private GameObject _audioPrefab;
    [SerializeField] private AudioClip explosionSFX;

    private void Update()
    {
        vfxLength -= Time.deltaTime;
        if (vfxLength < 0)
        {
            GameObject newAudioPrefab = Instantiate(_audioPrefab, transform.position, Quaternion.identity);
            newAudioPrefab.GetComponent<AudioSource>().clip = explosionSFX;
            newAudioPrefab.GetComponent<AudioSource>().Play();
            newAudioPrefab.GetComponent<TimedDestroy>().length = newAudioPrefab.GetComponent<AudioSource>().clip.length;
            Destroy(gameObject);
        }
    }
}
