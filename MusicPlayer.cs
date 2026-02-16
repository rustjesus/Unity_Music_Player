using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    public AudioClip[] songs;
    [HideInInspector] public AudioSource audioSource;
    private int currentSongIndex;
    private bool loopingMusic = false;

    private void Start()
    {
        audioSource = GetComponent <AudioSource>();
        if (songs.Length > 0)
        {
            // Initialize with a random song
            currentSongIndex = Random.Range(0, songs.Length);
            PlayCurrentSong();
        }
        else
        {
            Debug.LogError("No songs in the array.");
        }
    }

    private void Update()
    {
        if (!audioSource.isPlaying)
        {
            // Current song has finished playing, play a new random song
            PlayRandomSong();
        }
    }

    private void PlayCurrentSong()
    {
        if (currentSongIndex >= 0 && currentSongIndex < songs.Length)
        {
            audioSource.clip = songs[currentSongIndex];
            float maxVolume = FindMaxVolume(audioSource.clip);
            audioSource.volume = maxVolume;
            audioSource.Play();
        }
    }

    public void PlayRandomSong()
    {
        // Ensure we don't play the same song consecutively
        int newSongIndex;
        do
        {
            newSongIndex = Random.Range(0, songs.Length);
        } while (newSongIndex == currentSongIndex);

        currentSongIndex = newSongIndex;
        PlayCurrentSong();
    }
    private float FindMaxVolume(AudioClip clip)
    {
        float[] samples = new float[clip.samples * clip.channels];
        clip.GetData(samples, 0);

        float maxVolume = 0;
        for (int i = 0; i < samples.Length; i++)
        {
            float sample = Mathf.Abs(samples[i]);
            if (sample > maxVolume)
            {
                maxVolume = sample;
            }
        }

        return maxVolume;
    }

    public void ToggleLoop()
    {
        loopingMusic = !loopingMusic;
        audioSource.loop = loopingMusic;
    }

    public void PlayNextSong()
    {
        // Increment the song index, and wrap around if it exceeds the array length
        currentSongIndex = (currentSongIndex + 1) % songs.Length;
        PlayCurrentSong();
    }

}