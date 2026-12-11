using UnityEngine;

public class PlayerLevelUP : MonoBehaviour
{
    [SerializeField] private Animator m_animator;
    [SerializeField] private Fade m_fade;
    [SerializeField] private ParticleEffect[] m_effects;

    private void Start()
    {
        if (m_animator != null)
        {
            m_animator.ResetTrigger("LevelUP");
            m_animator.SetTrigger("LevelUP");
            PlayEffect(0);
            PlayEffect(1);
            PlayEffect(2);
        }
    }

    public void OnLevelUPPoseStart()
    {
        m_fade?.FadeIn();
    }

    public void PlayEffect(int index)
    {
        if (index < 0 || index >= m_effects.Length)
        {
            return;
        }
        m_effects[index].PlayEffect(0.3f);
        Debug.Log("effectçƒê∂");
    }

    public void OnLevelUPPoseEnd()
    {
        m_fade?.FadeOut();
    }
}
