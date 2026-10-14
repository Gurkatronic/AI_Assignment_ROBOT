using UnityEngine;
using UnityEngine.UI;

public class UIPlayerSystem : MonoBehaviour
{
    [SerializeField] private Image crosshair;
    void Update()
    {
        crosshair.gameObject.SetActive(Input.GetMouseButton(1));
    }
}
