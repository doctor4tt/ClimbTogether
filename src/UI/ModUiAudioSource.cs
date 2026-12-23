using System;
using System.Linq;
using UnityEngine;

namespace ClimbTogether.src.UI
{
    public static class ModUiAudio
    {
        private static AudioSource _uiSource;
        private static AudioClip _clickClip;

        public static void PlayClick()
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

            if (_clickClip == null)
            {
                // Grab a loaded vanilla UI click clip by name
                _clickClip = Resources.FindObjectsOfTypeAll<AudioClip>()
                    .FirstOrDefault(c => c.name.ToLower().Contains("click") || c.name.ToLower().Contains("button"));
            }

            if (_clickClip != null)
            {
                _uiSource.PlayOneShot(_clickClip);
            }
        }
    }
}
