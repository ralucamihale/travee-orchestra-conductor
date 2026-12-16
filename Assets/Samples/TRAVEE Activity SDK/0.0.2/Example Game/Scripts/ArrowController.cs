using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class ArrowController : MonoBehaviour
{
    [SerializeField] private UnityEvent onActionMade = new UnityEvent();

    void Start()
    {
        gameObject.SetActive(false);
    }

    public void onWarning(int direction)
    {
        gameObject.transform.rotation =
            direction == -1 ? Quaternion.Euler(0, 0, 180) : Quaternion.identity;

        gameObject.SetActive(true);
    }

    private void onInteracted()
    {
        if (!gameObject.activeSelf)
            return;

        onActionMade.Invoke();
        gameObject.SetActive(false);
    }

    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            onInteracted();
    }
}
