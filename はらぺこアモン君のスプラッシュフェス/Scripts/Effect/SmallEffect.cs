using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SmallEffect : MonoBehaviour
{
    [SerializeField]
    public ParticleSystem particleEffect;

    [SerializeField]
    private bool playSmallEffect = false;



    private void Update()
    {
        if (playSmallEffect)
        {
            StopSmallEffect();
        }
    }


    public void StartSmallEffect(float duration)
    {

        if (particleEffect != null)
        {
            particleEffect.Play();
            playSmallEffect = true;
        }
    }

    private void StopSmallEffect()
    {
        if (particleEffect != null)
        {
            particleEffect.Stop();
            playSmallEffect = false;
        }
    }
}
