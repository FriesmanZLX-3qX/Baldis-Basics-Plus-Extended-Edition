using BaldisBasicsPlusExtendedEdition.Helpers;
using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using BaldisBasicsPlusExtendedEdition.Cache;
namespace BaldisBasicsPlusExtendedEdition.Game.Objects;
public class ViewerMail : MonoBehaviour
{
    private Canvas canvas;
    private RawImage rawImage;
    private VideoPlayer videoPlayer;
    private RenderTexture renderTexture;
    public bool isPlaying;
    public event Action OnPlaybackFinished;

    public void Play()
    {

        this.Cleanup();
        canvas = ObjectHelper.CreateCanvas(true);
        canvas.overrideSorting = true;
        canvas.sortingOrder = 10000; //???
        GameObject blackScreen = new("BlackScreen", typeof(RectTransform), typeof(Image));

        blackScreen.transform.SetParent(canvas.transform, false);

        Image blackImage = blackScreen.GetComponent<Image>();
        blackImage.color = Color.black;
        blackImage.raycastTarget = false;

        RectTransform blackRect = blackScreen.GetComponent<RectTransform>();
        blackRect.anchorMin = Vector2.zero;
        blackRect.anchorMax = Vector2.one;
        blackRect.offsetMin = Vector2.zero;
        blackRect.offsetMax = Vector2.zero;
        renderTexture = new(640, 480, 0);
        GameObject imageObj = new("ViewerMailImage", [typeof(RectTransform), typeof(RawImage)])
        {
            layer = canvas.gameObject.layer
        };
        imageObj.transform.SetParent(canvas.transform, false);
        rawImage = imageObj.GetComponent<RawImage>();
        rawImage.texture = renderTexture;
        RectTransform rect = rawImage.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        videoPlayer = gameObject.AddComponent<VideoPlayer>();
        videoPlayer.playOnAwake = false;
        videoPlayer.isLooping = false;
        videoPlayer.source = VideoSource.Url;
        videoPlayer.url = new Uri(AssetCache.videos["viewer_mail"].path).AbsoluteUri;
        videoPlayer.renderMode = VideoRenderMode.RenderTexture;
        videoPlayer.targetTexture = renderTexture;
        videoPlayer.timeSource = VideoTimeSource.AudioDSPTimeSource;
        videoPlayer.timeReference = VideoTimeReference.Freerun;
        videoPlayer.prepareCompleted += @internal;
        videoPlayer.loopPointReached += OnVideoFinished;
        videoPlayer.errorReceived += OnVideoError;
        videoPlayer.Prepare();
        videoPlayer.Play();
        isPlaying = true;
    }

    private void @internal(VideoPlayer source)
    {
        source.Play();
        isPlaying = true;
    }

    private void OnVideoFinished(VideoPlayer source)
    {
        isPlaying = false;
        this.Cleanup();
        OnPlaybackFinished?.Invoke();
    }

    private void OnVideoError(VideoPlayer source, string message)
    {
        Debug.LogError($"An exception occured while playing video! {message}");
        isPlaying = false;
        this.Cleanup();
        CoreGameManager.Instance.disablePause = false;
        OnPlaybackFinished?.Invoke();
    }

    public void Stop()
    {
        isPlaying = false;
        this.Cleanup();
        CoreGameManager.Instance.disablePause = false;
        OnPlaybackFinished?.Invoke();
    }

    private void Cleanup()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= OnVideoFinished;
            videoPlayer.errorReceived -= OnVideoError;

            videoPlayer.Stop();
            Destroy(videoPlayer);

            videoPlayer = null;
        }

        if (canvas != null)
        {
            Destroy(canvas.gameObject);
            canvas = null;
        }

        if (renderTexture != null)
        {
            renderTexture.Release();
            Destroy(renderTexture);

            renderTexture = null;
        }

        rawImage = null;
    }

    private void OnDestroy()
    {
        this.Cleanup();
    }
}
