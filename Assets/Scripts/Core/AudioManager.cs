using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    AudioContainer myContainer = new();

    [SerializeField] AudioMixer myMixer;

    public static AudioManager Instance;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        UpdateVolumes();
    }

    void UpdateVolumes()
    {
        myMixer.SetFloat("MasterVolume", ConvertVolume(myContainer.MasterVolume));
        myMixer.SetFloat("BGMVolume", ConvertVolume(myContainer.BGMVolume));
        myMixer.SetFloat("Bgm1Volume", ConvertVolume(myContainer.Bgm1Volume));
        myMixer.SetFloat("Bgm2Volume", ConvertVolume(myContainer.Bgm2Volume));
        myMixer.SetFloat("SFXVolume", ConvertVolume(myContainer.SFXVolume));
        myMixer.SetFloat("AtmosphereVolume", ConvertVolume(myContainer.AtmosphereVolume));
        myMixer.SetFloat("DialogueVolume", ConvertVolume(myContainer.DialogueVolume));
        myMixer.SetFloat("VoiceVolume", ConvertVolume(myContainer.VoiceVolume));
    }

    float ConvertVolume(float incoming)
    {
        return Mathf.Log10(Mathf.Clamp(incoming, 0.0001f, 1f)) * 20f;
    }

    public void SetContainer(AudioContainer aContainer)
    {
        myContainer = aContainer;
        UpdateVolumes();
    }

    public AudioContainer GetContainer()
    {
        return myContainer;
    }

}

public class AudioContainer
{
    //Ranges from 0 - 1
    public float MasterVolume = .8f;
    public float BGMVolume = .8f;
    public float Bgm1Volume = .8f;
    public float Bgm2Volume = .8f;
    public float SFXVolume = .8f;
    public float AtmosphereVolume = .8f;
    public float DialogueVolume = .8f;
    public float VoiceVolume = .8f;
}
