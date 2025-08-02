using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class NewGameButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Image buttonImage;
    private Text buttonText; 
    private Color defaultColor;
    private Color defaultTextColor;

    public Color hoverColor = Color.gray; 
    public Color hoverTextColor = Color.black; 

    void Start()
    {
        buttonImage = GetComponent<Image>(); 
        buttonText = GetComponentInChildren<Text>(); 

        if (buttonImage != null)
        {
            defaultColor = buttonImage.color; 
        }

        if (buttonText != null)
        {
            defaultTextColor = buttonText.color; 
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (buttonImage != null)
        {
            buttonImage.color = hoverColor; 
        }

        if (buttonText != null)
        {
            buttonText.color = hoverTextColor; 
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (buttonImage != null)
        {
            buttonImage.color = defaultColor; 
        }

        if (buttonText != null)
        {
            buttonText.color = defaultTextColor;
        }
    }
}
