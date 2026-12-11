using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    [SerializeField]
    private AudioSource audioSource = null;

    [SerializeField]
    private List<AudioClip> audioClips = new List<AudioClip>();

    public static SoundManager Instance = null;

    public enum Sound
    {
        SodaCharged,
        NormalShot,
        MaxShot,
        PlayerHit,
        WallBreak,
        GetItem,
        Select,
        Charge,
        Cracker,
        Cracker2,
        Cracker3,
        BigClap,
        SmallClap,
        Check,
        RockPop,
        Evo,
        Ready,
        Go,
        Finish,
        DrumRoll,
        Cymbal,
        Ranking,

    }

    private void Start()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }
    }


    public void OnPlayOneShot(int Sound)
    {
        audioSource.PlayOneShot(audioClips[Sound]);
    }

    /// <summary>
    /// Soundのなまえを指定して再生します
    /// </summary>
    /// <param name="Sound">BGMの名前</param>
    public void OnPlay(int Sound)
    {
        audioSource.clip = audioClips[Sound];
        audioSource.loop = true;
        audioSource.Play();
    }

    /// <summary>
    /// 再生しているSoundを止めます
    /// </summary>
    public void OnStop(int Sound)
    {
        audioSource.clip = audioClips[Sound];
        audioSource.Stop();
    }
}
