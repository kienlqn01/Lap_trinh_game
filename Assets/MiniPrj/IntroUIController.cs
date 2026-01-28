using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class IntroUIController : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string gameplaySceneName = "GameScene";

    public void StartGame()
    {
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void SkipVideo()
    {
        if (videoPlayer != null)
        {
            videoPlayer.Stop();
        }
    }
}
