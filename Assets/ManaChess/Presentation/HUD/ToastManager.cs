using UnityEngine;

public class ToastManager : MonoBehaviour
{
    [SerializeField] GameObject toastPrefab;

    public void ShowToast(string toastType, string message)
    {
        ToastItem toastItem = toastPrefab.GetComponent<ToastItem>();
        toastItem.SpawnToast(toastType, message, transform);

        int toastCount = transform.childCount;

        while (toastCount > 3)
        {
            Destroy(transform.GetChild(0).gameObject);
            toastCount -= 1;
        }
    }
}
