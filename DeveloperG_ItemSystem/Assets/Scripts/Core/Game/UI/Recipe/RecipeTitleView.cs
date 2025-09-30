using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RecipeTitleView : MonoBehaviour
{
    [SerializeField]
    private Image iconImage;
    [SerializeField]
    private TextMeshProUGUI displayNameText;

    private Recipe target;

    public Recipe Target
    {
        get => target;
        set
        {
            if (target == value)
                return;

            target = value;
            iconImage.sprite = target.Icon;
            displayNameText.text = target.DisplayName;
        }
    }
}
