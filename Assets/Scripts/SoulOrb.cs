using UnityEngine;

public class SoulOrb : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ParticleSystem soulParticles;
    [SerializeField] private Light soulLight;

    [Header("Destruction Settings")]
    [SerializeField] private int burstParticles = 80;
    [SerializeField] private float burstSpeed = 2.5f;
    [SerializeField] private float destroyDelay = 3f;

    [Header("Audio References")]
    [SerializeField] private AudioSource defaultAudio;
    [SerializeField] private AudioSource collectedAudio;

    private bool isDestroyed;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            DestroyOrb();
        }
    }

    public void DestroyOrb()
    {
        if (isDestroyed)
            return;

        isDestroyed = true;

        // Stop ambient audio.
        if (defaultAudio != null)
            defaultAudio.Stop();

        // Play collection audio.
        if (collectedAudio != null)
            collectedAudio.Play();

        // Update the soul counter.
        if (GameManager.Instance != null)
            GameManager.Instance.CollectSoul();

        // Hide the orb and disable collisions.
        GetComponent<MeshRenderer>().enabled = false;
        GetComponent<SphereCollider>().enabled = false;

        // Stop floating.
        SoulOrbMovement movement =
            GetComponent<SoulOrbMovement>();

        if (movement != null)
            movement.enabled = false;

        // Turn off the light.
        if (soulLight != null)
            soulLight.enabled = false;

        // Release the particle burst.
        if (soulParticles != null)
        {
            soulParticles.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            var main = soulParticles.main;

            main.loop = false;
            main.startSpeed = burstSpeed;
            main.startLifetime = 1.5f;
            main.startSize = 0.12f;
            main.maxParticles = 200;

            main.simulationSpace =
                ParticleSystemSimulationSpace.World;

            main.stopAction = ParticleSystemStopAction.None;

            var emission = soulParticles.emission;
            emission.enabled = false;

            soulParticles.Play();
            soulParticles.Emit(burstParticles);
        }

        // Remove the orb.
        Destroy(gameObject, destroyDelay);
    }
}