using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndingChecker : MonoBehaviour
{
    public List<EndingsScriptableObject> EndingsScriptableObjectList;

    public Transform EndingsParent;

    public GameObject EndingPrefab;

    [Header("Showcase")]
    public TMP_Text CounterText;
    public Color LockedPictureTint = new Color(0.06f, 0.1f, 0.22f, 1f);
    public Color LockedCardTint = new Color(0.55f, 0.6f, 0.75f, 1f);
    public Color HintColor = new Color(0.62f, 0.7f, 0.85f, 1f);

    private void Start()
    {
        int gathered = 0;

        foreach (var ending in EndingsScriptableObjectList)
        {
            bool isGathered = ending.IsGathered;
            if (isGathered) gathered++;

            Transform card = Instantiate(EndingPrefab, EndingsParent, false).transform;

            // Children: 0 Panel, 1 picture, 2 name, 3 gathered badge
            Image picture = card.GetChild(1).GetComponent<Image>();
            picture.sprite = ending.EndingSprite;

            // Unfound endings show only a silhouette and no name, so they are not spoiled
            if (!isGathered)
            {
                picture.color = LockedPictureTint;
                card.GetComponent<Image>().color = LockedCardTint;
            }

            // An unfound ending shows a dim hint in place of its name
            string locked = string.IsNullOrEmpty(ending.Hint) ? "???" : $"<color=#{ColorUtility.ToHtmlStringRGB(HintColor)}>{ending.Hint}</color>";
            card.GetChild(2).GetComponent<TMP_Text>().text = isGathered ? ending.EndingName : locked;
            card.GetChild(3).gameObject.SetActive(isGathered);
        }

        if (CounterText != null)
        {
            CounterText.text = $"ENDINGS  {gathered}/{EndingsScriptableObjectList.Count}";
        }
    }
}
