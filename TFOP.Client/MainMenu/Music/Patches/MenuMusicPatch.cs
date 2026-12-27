using BepInEx.Logging;
using EFT.UI;
using HarmonyLib;
using UnityEngine;
using System.Collections;
using TFOP.Client.Configuration;

namespace TFOP.Client.MainMenu.Music.Patches
{
    [HarmonyPatch(typeof(GUISounds), nameof(GUISounds.PlayMenuBackgroundMusic))]
    public class MenuMusicPatch
    {
        private static readonly ManualLogSource Log = BepInEx.Logging.Logger.CreateLogSource("TFOP.MenuMusic");
        private static bool LoadRequested = false;
        private static bool IsLoading = false;

        [HarmonyPrefix]
        public static bool ReplaceMusic(GUISounds __instance, ref AudioClip[] ____mainMenuMusic, ref int ____currentMusicIndex)
        {
            if (!ClientModOptionsLoader.Options.CustomMenuMusic)
            {
                return true;
            }

            if (!LoadRequested)
            {
                LoadRequested = true;
                IsLoading = true;

                __instance.StartCoroutine(LoadAndPlay(__instance));

                return false;
            }

            if (IsLoading)
            {
                return false;
            }

            if (MenuMusicLoader.PlayList == null || MenuMusicLoader.PlayList.Length < 2 )
            {
                return true;
            }

           if (ReferenceEquals(____mainMenuMusic, MenuMusicLoader.PlayList))
            {
                return true;
            }

            ____mainMenuMusic = MenuMusicLoader.PlayList;
            ____currentMusicIndex = -1;

            Log.LogInfo($"Main Menu playlist replaced");

            return true;
        }

        private static IEnumerator LoadAndPlay(GUISounds instance)
        {
            yield return MenuMusicLoader.LoadMusic();
            IsLoading = false;

            if (instance != null)
            {
                instance.PlayMenuBackgroundMusic();
            }
        }

        [HarmonyPostfix]
        static void CheckPlayback(AudioSource ___audioSource_3)
        {
            if (IsLoading || ___audioSource_3 == null)
            {
                return;
            }

            Log.LogInfo($"Track={___audioSource_3.clip?.name}, Length={___audioSource_3.clip?.length}, State={___audioSource_3.clip?.loadState}, Playing={___audioSource_3.isPlaying}, Volume={___audioSource_3.volume}, Muted={___audioSource_3.mute}, Enabled={___audioSource_3.enabled}, Active={___audioSource_3.gameObject.activeInHierarchy}, Frame={Time.frameCount}");
        }
    }
}
