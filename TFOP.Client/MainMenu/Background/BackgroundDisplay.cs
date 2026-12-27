using BepInEx.Logging;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

namespace TFOP.Client.MainMenu.Background
{
    public class BackgroundDisplay : MonoBehaviour
    {
        private RawImage? TestImage;
        VideoFrameDecoder Decoder = new VideoFrameDecoder();
        Texture2D? Frame;
        Rect BaseUvRect;
        Vector2 CurrentParallax;
        private const int PreBufferedFrames = 12;
        private float FrameTimer = 0f;
        private bool PlaybackStarted = false;
        private bool PlaybackRequested = false;

        private static readonly ManualLogSource Log = BepInEx.Logging.Logger.CreateLogSource("TFOP.BackgroundDisplay");

        byte[] bytes = new byte[VideoFrameDecoder.FrameSize];
        public void ShowBackground()
        {
            Log.LogInfo($"Starting background {Time.realtimeSinceStartup}");

            var modPath = Path.GetDirectoryName(typeof(Plugin).Assembly.Location);
            string videoPath = Path.Combine(modPath, "Data\\Background\\Main.webm");
            string ffmpegPath = Path.Combine(modPath, "Data\\Tools\\ffmpeg.exe");



            if (Frame == null)
            {
                Frame = new Texture2D(
                        VideoFrameDecoder.FrameWidth,
                        VideoFrameDecoder.FrameHeight,
                        TextureFormat.RGB24,
                        false
                        );
            }

            if (!Decoder.StartDecoder(ffmpegPath, videoPath))
            {
                Log.LogError("StartDecoder failed");
                return;
            }

            PlaybackRequested = true;

            if (TestImage == null)
            {
                var backgroundObject = new GameObject("TFOP.Background", typeof(RectTransform), typeof(RawImage));
                TestImage = backgroundObject.GetComponent<RawImage>();

                backgroundObject.transform.SetParent(transform, false);
                backgroundObject.transform.SetAsFirstSibling();

                TestImage.rectTransform.anchorMin = Vector2.zero;
                TestImage.rectTransform.anchorMax = Vector2.one;
                TestImage.rectTransform.offsetMin = Vector2.zero;
                TestImage.rectTransform.offsetMax = Vector2.zero;

                TestImage.texture = Frame;

                TestImage.color = Color.white;

                TestImage.raycastTarget = false;

                TestImage.gameObject.SetActive(false);
            }

            UpdateAspectRatio();
        }

        public void HideBackground()
        {
            PlaybackStarted = false;
            PlaybackRequested = false;
            FrameTimer = 0;

            Log.LogInfo($"Hiding Background {Time.realtimeSinceStartup}");

            if (TestImage != null)
            {
                TestImage.gameObject.SetActive(false);
            }

            Decoder.StopDecoder();
        }

        private void Update()
        {
            if (Frame == null || TestImage == null || !PlaybackRequested)
            {
                return;
            }

            UpdateParallax();

            var playbackInterval = 1f / VideoFrameDecoder.FrameRate;

            if (!PlaybackStarted)
            {
                if (Decoder.AvailableFrames < PreBufferedFrames)
                {
                    return;
                }

                PlaybackStarted = true;

                FrameTimer = playbackInterval;
            }
            else
            {
                FrameTimer += Time.unscaledDeltaTime;
            }

            if (FrameTimer < playbackInterval)
            {
                return;
            }

            if (!Decoder.TryCopyFrame(bytes))
            {
                PlaybackStarted = false;
                FrameTimer = 0;
                return;
            }
            else
            {
                FrameTimer = FrameTimer - playbackInterval;
            }

            Frame.LoadRawTextureData(bytes);
            Frame.Apply(false, false);

            if (!TestImage.gameObject.activeSelf)
            {
                Log.LogInfo($"First frame displayed {Time.realtimeSinceStartup}");
            }

            TestImage.gameObject.SetActive(true);
        }

        private void OnDisable()
        {
            Log.LogInfo($"Background disabled {Time.realtimeSinceStartup}");

            HideBackground();
        }

        private void OnDestroy()
        {
            Log.LogInfo($"Background destroyed {Time.realtimeSinceStartup}");

            HideBackground();
            Destroy(Frame);
        }

        private void UpdateAspectRatio()
        {
            if (TestImage == null)
            {
                return;
            }

            var screenAR = Screen.width / (float)Screen.height;
            var visibleTexuteHeight = 0.96f / screenAR;
            var visibleTexuteWidth = 0.96f;
            var horizontalOffset = (1f - visibleTexuteWidth) / 2f;
            var verticalOffset = (1f - visibleTexuteHeight) / 2f;

            BaseUvRect = new Rect(horizontalOffset, verticalOffset, visibleTexuteWidth, visibleTexuteHeight);

            TestImage.uvRect = BaseUvRect;
        }

        private void UpdateParallax()
        {
            if (TestImage == null)
            {
                return;
            }

            var mousePosition = Input.mousePosition;

            float normalizedX = (mousePosition.x / Screen.width) * 2f - 1f;
            normalizedX = Mathf.Clamp(normalizedX, -1, 1);
            float normalizedY = (mousePosition.y / Screen.height) * 2f - 1f;
            normalizedY = Mathf.Clamp(normalizedY, -1, 1);

            Vector2 mouseCoordinates = new Vector2(normalizedX * 0.01f, normalizedY * 0.01f);

            CurrentParallax = Vector2.Lerp(CurrentParallax, mouseCoordinates, Time.unscaledDeltaTime * 4f);

            Rect newRect = new Rect(BaseUvRect.x + CurrentParallax.x, BaseUvRect.y + CurrentParallax.y, BaseUvRect.width, BaseUvRect.height);

            TestImage.uvRect = newRect;
        }
    }
}