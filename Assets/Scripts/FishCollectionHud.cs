using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class FishCollectionHud : MonoBehaviour
{
    [Serializable]
    private class FishSlot
    {
        public string fishName;
        public Image slotImage;
        public Sprite collectedSprite;
    }

    [SerializeField] private FishSlot[] slots;
    [SerializeField] private FishSlot[] gameOverSlots;


    public void RevealFish(string fishName)
    {
        foreach (FishSlot slot in slots)
        {
            if (slot.fishName != fishName)
            {
                continue;
            }

            if (slot.slotImage.sprite != slot.collectedSprite)
            {
                slot.slotImage.sprite = slot.collectedSprite;
            }

            break;
        }
        foreach (FishSlot slot in gameOverSlots)
        {
            if (slot.fishName != fishName)
            {
                continue;
            }
            if (slot.slotImage.sprite != slot.collectedSprite)
            {
                slot.slotImage.sprite = slot.collectedSprite;
            }
            break;
        }
    }
}