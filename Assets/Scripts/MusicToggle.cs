using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MusicToggle : MonoBehaviour
{
    [SerializeField] Image switchImage;
    [SerializeField] Sprite switchOn;
    [SerializeField] Sprite switchOff;
    [SerializeField] TMP_Text stateText;
    [SerializeField] string prefix = "Music: ";

    const string Key = "MusicOn";

    public static bool MusicOn => PlayerPrefs.GetInt(Key, 1) == 1;

    void Start()
    {
        Apply();
    }

    public void Toggle()
    {
        PlayerPrefs.SetInt(Key, MusicOn ? 0 : 1);
        PlayerPrefs.Save();
        Apply();
    }

    void Apply()
    {
        bool on = MusicOn;
        if (switchImage != null) switchImage.sprite = on ? switchOn : switchOff;
        if (stateText != null) stateText.text = prefix + (on ? "On" : "Off");

        if (MusicPlayer.Instance != null) MusicPlayer.Instance.ApplyMute();
    }
}