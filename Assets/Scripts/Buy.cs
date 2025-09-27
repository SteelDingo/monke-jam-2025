using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class Buy : MonoBehaviour
{
    public bool canInteract;
    public Button button;
    public int price;       // this button's cost
    public Walker walker;
    public UnityEvent onClickEvent;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // check points
        // button is interactable if enough points
        if (walker.points >= price)
        {
            canInteract = true;
            button.interactable = true;
            //onClickEvent.Invoke();
        }
        else
        {
            canInteract = false;
            button.interactable = false;
        }
    }
}
