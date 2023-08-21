using UnityEngine;
using UnityEngine.Audio;

public class AudioMixerManager : MonoBehaviour
{
    public AudioMixer audioMixer;

    public void SetMasterMixerVolume(float volume)
    {
        this.audioMixer.SetFloat("master", volume);
    }

    public void SetSoundEffectMixerVolume(float volume)
    {
        this.audioMixer.SetFloat("se", volume);
    }

    public void SetBgmMixerVolume(int volume)
    {
        this.audioMixer.SetFloat("BGM", volume);
    }
}
