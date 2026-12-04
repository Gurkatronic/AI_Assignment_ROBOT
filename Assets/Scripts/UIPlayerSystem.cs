using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class UIPlayerSystem : MonoBehaviour
{
    [SerializeField] private Image crosshair;
    [SerializeField] private Image healthbar;
    [SerializeField] private TextMeshProUGUI healthtext;
    [SerializeField] Volume volume;
    public void UpdatePlayerUI(bool isAiming)
    {
        crosshair.gameObject.SetActive(isAiming);
    }

    public void UpdateHealth(float aMax, float aCurrent)
    {
        float t = aCurrent / aMax;
        healthbar.fillAmount = t;
        healthtext.text = aCurrent.ToString("F1") + "/" + aMax.ToString("F1");

        volume.profile.TryGet<LensDistortion>(out LensDistortion distortion);
        if (distortion) distortion.intensity.value = Mathf.Lerp(0.6f, 0.12f, t);

        volume.profile.TryGet<Vignette>(out Vignette vignette);
        if (vignette) vignette.intensity.value = Mathf.Lerp(0.4f, 0.2f, t);

        volume.profile.TryGet<ChromaticAberration>(out ChromaticAberration chrom);
        if (chrom) chrom.intensity.value = Mathf.Lerp(1, 0, t);
    }
}
