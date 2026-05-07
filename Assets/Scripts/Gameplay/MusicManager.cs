using UnityEngine;
using UnityEngine.UI;

public class MusicManager : MonoBehaviour {
    static MusicManager Instance;
    AudioSource audioSource;
    public AudioClip BGMusic;
    //[SerializeField] Slider musicSlider;

    void Awake() {
        if(Instance == null) {
            Instance = this;
            audioSource = GetComponent<AudioSource>();
            // manager game object containing this script won't be destroyed if the scene changes
            DontDestroyOnLoad(gameObject);
        }
        else {
            Destroy(gameObject);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        if(BGMusic != null) {
            PlayBGMusic(false, BGMusic);
        }

        //musicSlider.onValueChanged.AddListener(delegate { SetVolume(musicSlider.value); });
    }

    public void PlayBGMusic(bool reset, AudioClip audioClip = null) {
        if(audioClip != null) {
            // set the audio clip to the new one
            audioSource.clip = audioClip;
        }
        
        if(audioSource.clip != null) {
            if(reset) {
                // stop the audio clip
                audioSource.Stop();
            }
            // play the audio clip
            audioSource.Play();
        }
    }

    public static void SetVolume(float volume) {
        Instance.audioSource.volume = volume;
    }
}