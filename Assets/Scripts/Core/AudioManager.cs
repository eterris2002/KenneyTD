using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Source")]
    [SerializeField] private AudioSource sfxSource;

    [Header("Global UI & Economy SFX")]
    [SerializeField] private AudioClip buildClip;
    [SerializeField] private AudioClip upgradeClip;
    [SerializeField] private AudioClip sellClip;
    [SerializeField] private AudioClip enemyDeathClip;

    [Header("Tuning")]
    [SerializeField] private float defaultVolume = 0.7f;
    [SerializeField] private Vector2 pitchJitter = new(0.92f, 1.08f);

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }
    }

    public void PlaySFX(AudioClip clip, float volumeScale = 1f, bool varyPitch = true)
    {
        if (clip == null || sfxSource == null) return;

        sfxSource.pitch = varyPitch ? Random.Range(pitchJitter.x, pitchJitter.y) : 1f;
        sfxSource.PlayOneShot(clip, defaultVolume * volumeScale);
    }

    public void PlayBuild() => PlaySFX(buildClip, 0.9f, false);
    public void PlayUpgrade() => PlaySFX(upgradeClip, 1f, false);
    public void PlaySell() => PlaySFX(sellClip, 0.85f, false);
    public void PlayEnemyDeath() => PlaySFX(enemyDeathClip, 0.75f, true);
}