using System;
using UnityEngine;

public class largeeffect : MonoBehaviour
{
    [SerializeField]
    public ParticleSystem particleEffect;

    [SerializeField]
    private bool playLargeeEffect = false;



    private void Update()
    {
        if (playLargeeEffect)
        {
            StopLargeeEffect();
        }
    }


    public void StartLargeeEffect(float duration)
    {

        if (particleEffect != null)
        {
            particleEffect.Play();
            playLargeeEffect = true;
        }
    }

    private void StopLargeeEffect()
    {
        if (particleEffect != null)
        {
            particleEffect.Stop();
            playLargeeEffect = false;
        }
    }
}
