using UnityEngine;

public class ParticleSystemPlay : MonoBehaviour
{
    [SerializeField] private ParticleSystem particlesToPlay;

    public void IntializeParticleSystem()
    {
        particlesToPlay.Play();
        Invoke(nameof(DestroyThis), particlesToPlay.main.duration);
    }

    private void DestroyThis()
    {
        Destroy(gameObject);
    }
}
