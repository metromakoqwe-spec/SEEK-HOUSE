using UnityEngine;

namespace SeekHouse.Voice
{
    public static class VoiceChatSettings
    {
        private const string MicrophoneKey = "SH_MicEnabled";
        private const string MicVolumeKey = "SH_MicVolume";
        private const string VoiceVolumeKey = "SH_VoiceVolume";

        public static bool MicrophoneEnabled
        {
            get => PlayerPrefs.GetInt(MicrophoneKey, 1) == 1;
            set
            {
                PlayerPrefs.SetInt(MicrophoneKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public static float MicrophoneVolume
        {
            get => PlayerPrefs.GetFloat(MicVolumeKey, 1f);
            set
            {
                PlayerPrefs.SetFloat(
                    MicVolumeKey,
                    Mathf.Clamp01(value)
                );
                PlayerPrefs.Save();
            }
        }

        public static float VoiceVolume
        {
            get => PlayerPrefs.GetFloat(VoiceVolumeKey, 1f);
            set
            {
                PlayerPrefs.SetFloat(
                    VoiceVolumeKey,
                    Mathf.Clamp01(value)
                );
                PlayerPrefs.Save();
            }
        }
    }
}
