using UnityEngine;
using System.Collections;

public class MusicLoopManager : MonoBehaviour
{
    [SerializeField] AudioSource musicSource;
    [SerializeField] int loopCountBeforeBreak = 2; 
    [SerializeField] float breakDuration = 5f;   

    int currentLoops = 0;

    void Start()
    {
        StartCoroutine(PlayMusicWithBreaks());
    }

    IEnumerator PlayMusicWithBreaks()
    {
        while (true)
        {
            musicSource.Play();
            currentLoops++;

            yield return new WaitWhile(() => musicSource.isPlaying);

            if (currentLoops >= loopCountBeforeBreak)
            {
                Debug.Log("Müzik molası veriliyor...");
                yield return new WaitForSeconds(breakDuration);
                currentLoops = 0;
            }
        }
    }
}