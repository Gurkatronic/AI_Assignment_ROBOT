using UnityEngine;
using UnityEngine.UI;

public class UIPlayerSystem : MonoBehaviour
{
    [SerializeField] private Image crosshair;
    public void UpdatePlayerUI(bool isAiming)
    {
        crosshair.gameObject.SetActive(isAiming);
    }
}
