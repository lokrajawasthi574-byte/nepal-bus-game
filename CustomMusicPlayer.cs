using UnityEngine;
using UnityEngine.UI;

public class CustomMusicPlayer : MonoBehaviour
{
    [Header("🎵 Audio Setup")]
    public AudioSource audioSource;
    public AudioClip[] mySongs;
    public Text songNameText;
    public Button nextButton;
    public Button prevButton;

    private int currentSongIndex = 0;

    void Start()
    {
        if (nextButton != null) nextButton.onClick.AddListener(PlayNext);
        if (prevButton != null) prevButton.onClick.AddListener(PlayPrevious);
        if (mySongs.Length > 0) PlaySong(0);
    }

    public void PlaySong(int index)
    {
        if (index < 0 || index >= mySongs.Length) return;
        currentSongIndex = index;
        audioSource.clip = mySongs[currentSongIndex];
        audioSource.Play();
        if (songNameText != null)
            songNameText.text = "🎵 " + mySongs[currentSongIndex].name;
    }

    public void PlayNext()
    {
        PlaySong((currentSongIndex + 1) % mySongs.Length);
    }

    public void PlayPrevious()
    {
        PlaySong((currentSongIndex - 1 + mySongs.Length) % mySongs.Length);
    }
} 
