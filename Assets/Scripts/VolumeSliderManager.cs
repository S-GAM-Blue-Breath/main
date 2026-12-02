
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class VolumeSliderManager : MonoBehaviour
{
    public Slider BGMSlider;
    public Slider SoundSlider;

    public TMP_Text BGMPercentText;
    public TMP_Text SoundPercentText;

    private RectTransform BGMHandle;
    private RectTransform SoundHandle;

    private RectTransform BGMTextRect;
    private RectTransform SoundTextRect;

    private void Start()
    {
        // 슬라이더 핸들 연결
        BGMHandle = BGMSlider.handleRect;
        SoundHandle = SoundSlider.handleRect;

        BGMTextRect = BGMPercentText.rectTransform;
        SoundTextRect = SoundPercentText.rectTransform;

        // 저장된 볼륨 불러오기
        BGMSlider.SetValueWithoutNotify(GameFlow.LoadBGMVolume());
        SoundSlider.SetValueWithoutNotify(GameFlow.LoadSoundVolume());

        // 슬라이더 이벤트 연결
        BGMSlider.onValueChanged.AddListener(UpdateBGMPercent);
        SoundSlider.onValueChanged.AddListener(UpdateSoundPercent);

        BGMSlider.onValueChanged.AddListener(OnBGMVolumeChanged);
        SoundSlider.onValueChanged.AddListener(OnSoundVolumeChanged);

        // 처음 퍼센트 표시
        UpdateBGMPercent(BGMSlider.value);
        UpdateSoundPercent(SoundSlider.value);
    }

    private void Update()
    {
        MovePercentText(BGMHandle, BGMTextRect, BGMSlider, BGMPercentText);
        MovePercentText(SoundHandle, SoundTextRect, SoundSlider, SoundPercentText);
    }

    private void MovePercentText(
        RectTransform handle,
        RectTransform textRect,
        Slider slider,
        TMP_Text percentText)
    {
        Vector3 worldPosition = handle.position;

        Vector3 localPosition =
            percentText.rectTransform.parent.InverseTransformPoint(worldPosition);

        textRect.localPosition = new Vector3(
            localPosition.x + 10f,
            localPosition.y + 50f,
            0f
        );
    }

    public void UpdateBGMPercent(float value)
    {
        BGMPercentText.text =
            Mathf.RoundToInt(value * 100) + "%";
    }

    public void UpdateSoundPercent(float value)
    {
        SoundPercentText.text =
            Mathf.RoundToInt(value * 100) + "%";
    }

    private void OnBGMVolumeChanged(float value)
    {
        GameFlow.SaveVolume(value, SoundSlider.value);
    }

    private void OnSoundVolumeChanged(float value)
    {
        GameFlow.SaveVolume(BGMSlider.value, value);
    }
}
