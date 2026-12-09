
using UnityEngine;

namespace SeekHouse.UI
{
    public static class CrosshairSettings
    {
        private const string GapKey = "SH_CrosshairGap";
        private const string ThicknessKey = "SH_CrosshairThickness";
        private const string LengthKey = "SH_CrosshairLength";
        private const string SizeKey = "SH_CrosshairSize";
        private const string ColorKey = "SH_CrosshairColor";
        private const string OpacityKey = "SH_CrosshairOpacity";
        private const string VisibleKey = "SH_CrosshairVisible";

        public static float Gap
        {
            get => PlayerPrefs.GetFloat(GapKey, 8f);
            set => SaveFloat(GapKey, Mathf.Clamp(value, 0f, 30f));
        }

        public static float Thickness
        {
            get => PlayerPrefs.GetFloat(ThicknessKey, 2f);
            set => SaveFloat(ThicknessKey, Mathf.Clamp(value, 1f, 10f));
        }

        public static float Length
        {
            get => PlayerPrefs.GetFloat(LengthKey, 12f);
            set => SaveFloat(LengthKey, Mathf.Clamp(value, 2f, 40f));
        }

        public static float Size
        {
            get => PlayerPrefs.GetFloat(SizeKey, 1f);
            set => SaveFloat(SizeKey, Mathf.Clamp(value, 0.5f, 2f));
        }

        public static float Opacity
        {
            get => PlayerPrefs.GetFloat(OpacityKey, 1f);
            set => SaveFloat(OpacityKey, Mathf.Clamp01(value));
        }

        public static Color CrosshairColor
        {
            get
            {
                return new Color(
                    PlayerPrefs.GetFloat(ColorKey + "_R", 0f),
                    PlayerPrefs.GetFloat(ColorKey + "_G", 1f),
                    PlayerPrefs.GetFloat(ColorKey + "_B", 1f),
                    Opacity
                );
            }
            set
            {
                PlayerPrefs.SetFloat(ColorKey + "_R", value.r);
                PlayerPrefs.SetFloat(ColorKey + "_G", value.g);
                PlayerPrefs.SetFloat(ColorKey + "_B", value.b);
                PlayerPrefs.Save();
            }
        }

        public static bool Visible
        {
            get => PlayerPrefs.GetInt(VisibleKey, 1) == 1;
            set
            {
                PlayerPrefs.SetInt(VisibleKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        private static void SaveFloat(string key, float value)
        {
            PlayerPrefs.SetFloat(key, value);
            PlayerPrefs.Save();
        }

        public static void ResetDefaults()
        {
            Gap = 8f;
            Thickness = 2f;
            Length = 12f;
            Size = 1f;
            Opacity = 1f;
            CrosshairColor = Color.cyan;
            Visible = true;
        }
    }
}
