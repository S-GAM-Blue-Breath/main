using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CollectionPopupManager : MonoBehaviour
{
    public GameObject CollectionPopup;
    
    [SerializeField]
    private Slider ProgressSlider;

    [SerializeField]
    private TMP_Text ProgressText;

    private RectTransform ProgressHandle;
    private RectTransform ProgressTextRect;

    [System.Serializable]
    private class CollectionSlot{
        public string fishName;
        public Image fishImage;
    }
    [SerializeField]
    private CollectionSlot[] collectionSlots;

    private void Start()
    {
        ProgressHandle = ProgressSlider.handleRect;
        ProgressTextRect = ProgressText.rectTransform;
    }

    private void Update() 
    {
        MoveProgressText();
    }

    public void OpenPopup(){
        ProgressSlider.interactable = false;
        float maxProgress = PlayerPrefs.GetFloat("Stage1_MaxProgress", 0f);
        ProgressSlider.value = maxProgress;
        ProgressText.text = Mathf.RoundToInt(maxProgress * 100f) + "%";
        LoadCollection();
        CollectionPopup.SetActive(true);
        
        
    }

    public void ClosePopup(){
        CollectionPopup.SetActive(false);
    }

    public void StartGame()
    {
        CollectionPopup.SetActive(false);
        GameFlow.StartSelectedStage();
    }

        private void MoveProgressText()
    {
        Vector3 worldPosition = ProgressHandle.position;

        Vector3 localPosition =
            ProgressTextRect.parent.InverseTransformPoint(worldPosition);

        ProgressTextRect.localPosition = new Vector3(
            localPosition.x,
            localPosition.y + 50f, 0f
        );
    }

    private void LoadCollection()
    {
        foreach (CollectionSlot slot in collectionSlots)
        {
            bool collected = GameFlow.HasCollectedFish(slot.fishName);
            slot.fishImage.gameObject.SetActive(collected);
        }
    }
}
