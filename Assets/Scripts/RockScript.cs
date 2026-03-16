using UnityEngine;

public class RockScript : MonoBehaviour
{
    [SerializeField] ParticleSystem collisionEffect;
    [SerializeField] AudioSource collisionAudio;

    CinemachineScript cinemachineScript;
    float stoneRange;


    private void Start()
    {
        cinemachineScript = FindFirstObjectByType<CinemachineScript>();
    }

    void OnCollisionEnter(Collision collision)
    {
        stoneRange = Vector3.Distance(transform.position, Camera.main.transform.position);
        ContactPoint contactPoint = collision.contacts[0];
        cinemachineScript.Shake(20f/stoneRange);
        Instantiate(collisionEffect, contactPoint.point, Quaternion.identity).Play();
        AudioSource.PlayClipAtPoint(collisionAudio.clip, contactPoint.point, 1);
    }
}
