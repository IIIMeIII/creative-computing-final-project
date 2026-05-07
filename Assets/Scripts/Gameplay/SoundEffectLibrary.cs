using System;
using System.Collections.Generic;
using UnityEngine;

public class SoundEffectLibrary : MonoBehaviour {
    // array of sound effects using the struct
    [SerializeField] SoundEffectGroup[] soundEffectGroups;

    // dicionary to store the name and audio clip of the sound effects
    Dictionary<string, List<AudioClip>> soundDictionary;

    void Awake() {
        InitialiseDictionary();
    }

    private void InitialiseDictionary() {
        soundDictionary = new Dictionary<string, List<AudioClip>>();

        foreach(SoundEffectGroup SEGroup in soundEffectGroups) {
            soundDictionary[ SEGroup.name ] = SEGroup.audioClips;
        }
    }

    public AudioClip GetRandomClip(string name) {
        // if the name of the clip is in the dictionary
        if(soundDictionary.ContainsKey(name)) {
            // store the clips
            List<AudioClip> audioClips = soundDictionary[ name ];

            if(audioClips.Count > 0) {
                // return random clip if the list length is > 0
                return audioClips[ UnityEngine.Random.Range(0, audioClips.Count) ];
            }
        }

        // no audio clips in list
        return null;
    }
}

// use this struct to populate the sound effect library as dictionaries cannot
// be viewed in the unity editor
[Serializable]
public struct SoundEffectGroup {
    public string name;
    public List<AudioClip> audioClips;
}