using UnityEngine;
using UnityEngine.Video;

public class VideoEndHandler : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject endUI;

    void Start()
    {
        endUI.SetActive(false);

        videoPlayer.loopPointReached += OnVideoEnd;
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        endUI.SetActive(true);
        Debug.Log("Video đã kết thúc");
    }
}
