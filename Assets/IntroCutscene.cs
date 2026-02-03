using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class IntroCutscene : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject endPanelUI;

    void Start()
    {
        endPanelUI.SetActive(false);

        videoPlayer.prepareCompleted += OnVideoPrepared;
        videoPlayer.loopPointReached += OnVideoFinished;

        videoPlayer.Prepare();
    }

    void OnVideoPrepared(VideoPlayer vp)
    {
        vp.Play();
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        endPanelUI.SetActive(true);

        // Auto chuyển scene sau 2s
        Invoke(nameof(LoadGame), 2f);
    }

    public void SkipVideo()
    {
        videoPlayer.Stop();
        LoadGame();
    }

    void LoadGame()
    {
        SceneManager.LoadScene("MiniProject");
    }
}
