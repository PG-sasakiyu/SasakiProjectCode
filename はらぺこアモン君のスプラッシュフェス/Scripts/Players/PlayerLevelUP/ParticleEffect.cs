using System.Collections;
using UnityEngine;

public class ParticleEffect : MonoBehaviour
{
    [SerializeField] private ParticleSystem m_particleSystem;

    public void PlayEffect(float delay = 0f)
    {
        StartCoroutine(PlayAfterDelay(delay));
    }

    private IEnumerator PlayAfterDelay(float delay)
    {
        if (m_particleSystem == null)
        {
            yield break;
        }
        if (delay > 0f)
        {
            yield return new WaitForSeconds(delay);
        }

        m_particleSystem.Stop();
        m_particleSystem.Clear();
        m_particleSystem.Play();
    }
}