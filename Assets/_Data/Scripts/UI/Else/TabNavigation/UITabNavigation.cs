using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UITabNavigation
{
    public static bool HandleTabNavigation()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            GameObject current = EventSystem.current.currentSelectedGameObject;
            if (current == null) return false;

            Selectable selectable = current.GetComponent<Selectable>();
            if (selectable == null) return false;

            Selectable next;
            bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            if (!shift)
            {
                next = selectable.FindSelectableOnDown();
                if (next == null)
                {
                    next = selectable.FindSelectableOnRight();
                }
            }
            else
            {
                next = selectable.FindSelectableOnUp();
                if (next == null)
                {
                    next = selectable.FindSelectableOnLeft();
                }
            }

            if (next != null)
            {
                EventSystem.current.SetSelectedGameObject(next.gameObject);
            }
        }

        return true;
    }
}
