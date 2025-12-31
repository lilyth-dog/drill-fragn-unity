using UnityEngine;

namespace DrillFragn.Core
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance;

        public AudioSource sfxSource;
        public AudioSource musicSource;

        [Header("Clips")]
        public AudioClip drillClip;
        public AudioClip buildClip;
        public AudioClip alertClip;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
            
            DontDestroyOnLoad(gameObject);
        }

        public void PlaySFX(AudioClip clip, float volume = 1f)
        {
            if (sfxSource && clip) sfxSource.PlayOneShot(clip, volume);
        }

        public void PlayDrill() => PlaySFX(drillClip);
        public void PlayBuild() => PlaySFX(buildClip);
    }
}
