using System;
using System.Linq;
using Unity.XGamingRuntime;
using UnityEngine;

namespace ClimbTogether.src.UI
{
    public static class ModUiAudio
    {
        private static AudioSource _uiSource;
        private static AudioClip _tabClickClip;
        private static AudioClip _buttonClickClip;
        private static AudioClip _hoverClip;

        public static void EnsureAudioSource()
        {
            if (_uiSource == null)
            {
                var go = new GameObject("ModUiAudioSource");
                GameObject.DontDestroyOnLoad(go);

                _uiSource = go.AddComponent<AudioSource>();
                _uiSource.spatialBlend = 0f; // 2D sound
                _uiSource.reverbZoneMix = 0f;
                _uiSource.bypassReverbZones = true;
                _uiSource.bypassEffects = true;
            }
        }

        public static void PlayHover()
        {
            EnsureAudioSource();

            if (_hoverClip == null)
            {
                // Grab a loaded vanilla UI click clip by name
                _hoverClip = Resources.FindObjectsOfTypeAll<AudioClip>()
                    .FirstOrDefault(c => c.name.ToLower().Contains("uiover"));
                CtLog.Info("Loaded tab click sound: " + _hoverClip.ToString());
            }

            if (_hoverClip != null)
            {
                _uiSource.PlayOneShot(_hoverClip);
            }
        }

        public static void PlayButtonClick()
        {
            EnsureAudioSource();

            if (_buttonClickClip == null)
            {
                // Grab a loaded vanilla UI click clip by name
                _buttonClickClip = Resources.FindObjectsOfTypeAll<AudioClip>()
                    .FirstOrDefault(c => c.name.ToLower().Contains("button2"));
                CtLog.Info("Loaded tab click sound: " + _buttonClickClip.ToString());
            }

            if (_buttonClickClip != null)
            {
                _uiSource.PlayOneShot(_buttonClickClip);
            }
        }

        public static void PlayTabClick()
        {
            EnsureAudioSource();

            if (_tabClickClip == null)
            {
                // Grab a loaded vanilla UI click clip by name
                _tabClickClip = Resources.FindObjectsOfTypeAll<AudioClip>()
                    .FirstOrDefault(c => c.name.ToLower().Contains("ui_goodbutton"));
                CtLog.Info("Loaded tab click sound: " + _tabClickClip.ToString());
            }

            if (_tabClickClip != null)
            {
                _uiSource.PlayOneShot(_tabClickClip);
            }
        }
    }
}
