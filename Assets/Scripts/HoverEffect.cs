using UnityEngine;
using UnityEngine.EventSystems;

public class HoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    [SerializeField] float _hoverScaleIncrease = 1.1f;
    [SerializeField] float _clickScaleIncrease = 1.3f;
    [SerializeField] float _tweenEffectDuration = 0.1f;
    [SerializeField] AudioClip _hoverSound;
    [SerializeField] AudioClip _clickSound;
    public void OnPointerDown(PointerEventData eventData)
    {
        if (_clickSound != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayAudio(_clickSound, AudioManager.SoundType.SFX, 1.0f, false);
        }
        LeanTween.cancel(gameObject);
        transform.localScale = Vector2.one * _clickScaleIncrease;
        LeanTween.scale(gameObject, Vector2.one, _tweenEffectDuration).setIgnoreTimeScale(true);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_hoverSound != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayAudio(_hoverSound, AudioManager.SoundType.SFX, 1.0f, false);
        }
        LeanTween.cancel(gameObject);
        LeanTween.scale(gameObject, Vector2.one * _hoverScaleIncrease, _tweenEffectDuration).setIgnoreTimeScale(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        LeanTween.cancel(gameObject);
        LeanTween.scale(gameObject, Vector2.one, _tweenEffectDuration).setIgnoreTimeScale(true);
    }
}
