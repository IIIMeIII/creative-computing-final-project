using UnityEngine;
using UnityEngine.UI;

public class SoundEffectManager : MonoBehaviour {
    // makes this class callable by any script
    static SoundEffectManager Instance;

    static AudioSource audioSource;
    static SoundEffectLibrary soundEffectLibrary;
    //[SerializeField] Slider sfxSlider;

    void Awake() {
        // make sure there is only one instance of this class
        if(Instance == null) {
            Instance = this;
            audioSource = GetComponent<AudioSource>();
            soundEffectLibrary = GetComponent<SoundEffectLibrary>();
            // manager game object containing this script won't be destroyed if the scene changes
            DontDestroyOnLoad(gameObject);
        }
        else {
            Destroy(gameObject);
        }
    }

    public static void Play(string soundName) {
        // store random clip
        AudioClip audioClip = soundEffectLibrary.GetRandomClip(soundName);

        if(audioClip != null) {
            // play sound
            audioSource.PlayOneShot(audioClip);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        //sfxSlider.onValueChanged.AddListener(delegate { SetVolume(sfxSlider.value); });
    }

    public static void SetVolume(float volume) {
        audioSource.volume = volume;
    }
}