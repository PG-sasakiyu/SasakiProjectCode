using UnityEngine;

public class DeleteEffect : MonoBehaviour
{
    [SerializeField]
    private ParticleSystem deleteEffect = null;

    private void FixedUpdate()
    {
        if (!deleteEffect.isPlaying)
        {
            Destroy(this.gameObject);
        }
    }
}
