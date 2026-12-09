using UnityEngine;

public class RockfallAudio : MonoBehaviour
{
    private static AudioClip falling;
    private static AudioClip landing;
    private AudioSource source;
    private bool landed;

    private void Awake()
    {
        if (!falling)
            falling = Resources.Load<AudioClip>("RaceAudio/RockFall");
        if (!landing)
            landing = Resources.Load<AudioClip>("RaceAudio/RockLanding");

        source = gameObject.AddComponent<AudioSource>();
        source.spatialBlend = 0.8f;
        source.minDistance = 8f;
        source.maxDistance = 55f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.dopplerLevel = 0f;
        source.clip = falling;
        source.volume = 0.4f;
        if (falling)
            source.Play();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (landed || collision.relativeVelocity.magnitude < 2f)
            return;

        landed = true;
        source.Stop();
        source.volume = 0.65f;
        if (landing)
            source.PlayOneShot(landing);
    }
}
