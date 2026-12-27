using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Networking;

using BepInEx.Logging;

namespace TFOP.Client.MainMenu.Music
{
    public static class MenuMusicLoader
    {
        private static readonly ManualLogSource Log = BepInEx.Logging.Logger.CreateLogSource("TFOP.MenuMusicLoader");

        public static AudioClip[]? PlayList {  get; private set; }

        public static IEnumerator LoadMusic()
        {
            var modPath = Path.GetDirectoryName(typeof(Plugin).Assembly.Location);
            string musicFolderPath = Path.Combine(modPath, "Data\\Music");

            if (!Directory.Exists(musicFolderPath))
            {
                Log.LogError($"Could not find music directory path: {musicFolderPath}");
                yield break;
            }

            List<AudioClip> loadedClips = new List<AudioClip>();

            foreach (var file in Directory.GetFiles(musicFolderPath, "*.wav"))
            {
                var filePathUrl = new Uri(file).AbsoluteUri;

                using var request = UnityWebRequestMultimedia.GetAudioClip(filePathUrl, AudioType.WAV);

                yield return request.SendWebRequest();

                if (request.result != UnityWebRequest.Result.Success)
                {
                    Log.LogError($"{file} {request.error}");
                    continue;
                }

                var clip = DownloadHandlerAudioClip.GetContent(request);

                if (clip != null)
                {
                    clip.name = Path.GetFileNameWithoutExtension(file);
                    loadedClips.Add(clip);
                    Log.LogInfo($"{clip.name}: Length={clip.length}, Samples={clip.samples}, Frequency={clip.frequency}, Channels={clip.channels}, State={clip.loadState}");
                }
            }

            foreach (var clip in loadedClips)
            {
                Log.LogInfo($"After disposal: {clip.name}, Length={clip.length}");
            }

            if (loadedClips.Count < 2)
            {
                Log.LogWarning("Loaded clips is less than 2");
                yield break;
            }

            PlayList = loadedClips.ToArray();

            Log.LogInfo($"Succesfully loaded {loadedClips.Count} clips");
        }
    }
}
