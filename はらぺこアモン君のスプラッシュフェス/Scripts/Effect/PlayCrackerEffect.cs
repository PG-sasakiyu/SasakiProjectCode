using UnityEngine;

public class PlayCrackerEffect : MonoBehaviour
{
    [SerializeField]
    private ParticleSystem m_particle = null;

    private bool m_isPlaying = false;

    private void FixedUpdate()
    {
        if (!m_particle.isPlaying && m_isPlaying)
        {
            Destroy(this.gameObject);
        }
    }

    public void PlayEffect()
    {
        SoundManager.Instance.OnPlayOneShot((int)SoundManager.Sound.Cracker);
        m_isPlaying = true;
        m_particle.Clear();
        m_particle.Play();
    }
}
