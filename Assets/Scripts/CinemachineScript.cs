using Cinemachine;
using UnityEngine;

public class CinemachineScript : MonoBehaviour
{
    CinemachineImpulseSource impulseSource;

    private void Start()
    {
        impulseSource = GetComponent<CinemachineImpulseSource>();
    }

    public void Shake(float impulseMult)
    {
        impulseSource.GenerateImpulse(impulseMult);
    }
}
