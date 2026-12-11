using System;
using UnityEngine;

public class EffectController : MonoBehaviour
{
    [SerializeField]
    public ParticleSystem particleEffect;

    [SerializeField]
    private bool playEffect = false;



    private void Update()
    {
        if (playEffect)
        {
            StopEffect();
        }
    }


    public void StartEffect(float duration)
    {

        if (particleEffect != null)
        {
            particleEffect.Play();
            playEffect = true;
        }
    }

    private void StopEffect()
    {
        if (particleEffect != null)
        {
            particleEffect.Stop();
            playEffect = false;
        }
    }
}
