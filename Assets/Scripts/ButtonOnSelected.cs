using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonOnSelected : MonoBehaviour, ISelectHandler// required interface when using the OnSelect method.
{
    //Do this when the selectable UI object is selected.
    public void OnSelect(BaseEventData eventData)
    {
        
    }
}