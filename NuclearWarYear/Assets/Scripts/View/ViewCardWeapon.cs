using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Model.paramTable;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Карта оружия (инцидента) на игровом столе.
/// Отвечает за отображение данных инцидента, реакцию на клик
/// и анимацию перемещения разыгранной карты в центр стола.
/// </summary>
public class ViewCardWeapon : MonoBehaviour, IPointerClickHandler
{
    // Максимальный случайный наклон карты при перемещении в центр, градусы.
    private const float RandomTiltDegrees = 8f;
    // Длительность анимации перемещения карты, секунды.
    private const float MoveDurationSeconds = 0.3f;
    // Индекс дочернего объекта, на котором расположена иконка карты.
    private const int IconCardChildIndex = 1;
    // Прозрачность карты, уже разыгранной в текущем ходу.
    private static readonly Color PlayedColor = new Color(1f, 1f, 1f, 0.35f);

    public Text Text;
    public TextMeshProUGUI TextCost;
    public Image SpriteIcon;

    private Incident _incident;
    private System.Action<Incident> _callback;
    private System.Action<Incident> _refreshViewCallback;

    /// <summary>
    /// Совпадает ли карта с указанным инцидентом по ссылке (одна и та же карта).
    /// </summary>
    public bool IsSameIncident(Incident incident)
    {
        return ReferenceEquals(_incident, incident);
    }

    /// <summary>
    /// Совпадает ли карта с указанным инцидентом по имени и иконке.
    /// Используется для вечных карт (Build/Propaganda), которые пересоздаются.
    /// </summary>
    public bool MatchesIncident(Incident incident)
    {
        return incident != null && _incident != null
            && incident.GetName() == _incident.GetName()
            && incident.GetImageId() == _incident.GetImageId();
    }

    /// <summary>
    /// Заполняет карту данными инцидента: название, урон, стоимость и иконку.
    /// </summary>
    public void SetParam(List<Sprite> iconCardList, Incident incident)
    {
        if (incident == null)
        {
            return;
        }

        Debug.Log("0602    Lid   " + incident.Name + "=" + incident.GetImageId());

        Text.text = incident.GetName().ToString() + (incident.Damage > 0 ? " Damage: " + incident.Damage : "");
        TextCost.text = incident.Cost.ToString();

        var iconCard = gameObject.transform.GetChild(IconCardChildIndex);
        ViewIconCard viewIconCard = iconCard.GetComponent<ViewIconCard>();
        viewIconCard.SetParam(iconCardList, incident.GetImageId());

        _incident = incident;
    }

    /// <summary>
    /// Визуально помечает карту как разыгранную (приглушает её),
    /// чтобы игрок видел, какие карты уже потрачены в текущем ходу.
    /// </summary>
    public void SetPlayed(bool played)
    {
        /*
        Debug.Log("0055  -   i   = "  );
        Color color = played ? PlayedColor : Color.white;

        if (Text != null)
        {
            Text.color = color;
        }
        if (TextCost != null)
        {
            TextCost.color = color;
        }
        if (SpriteIcon != null)
        {
            SpriteIcon.color = color;
        }
        */
    }

    public void SetCallback(System.Action<Incident> callback)
    {
        _callback = callback;
    }

    public void SetRefreshViewCallback(System.Action<Incident> refreshViewCallback)
    {
        _refreshViewCallback = refreshViewCallback;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        _callback?.Invoke(_incident);
        // Пересобираем раскладку карт: RefreshViewCard разложит все разыгранные
        // в этом ходу карты в центр стола со сдвигом.
        _refreshViewCallback?.Invoke(_incident);
    }

    public void AnimateToCenter()
    {
        AnimateToCenter(0f);
    }

    /// <summary>
    /// Анимирует карту в центр стола с горизонтальным смещением offsetX,
    /// чтобы несколько разыгранных карт лежали рядом, а не друг на друге.
    /// </summary>
    public void AnimateToCenter(float offsetX)
    {
        StartCoroutine(MoveCardToCenter(offsetX));
    }

    private IEnumerator MoveCardToCenter(float offsetX)
    {
        Transform card = gameObject.transform;
        Vector3 startPos = card.position;
        Vector3 targetPos = new Vector3(Screen.width * 0.5f + offsetX, Screen.height * 0.5f, startPos.z);
        Vector3 startScale = card.localScale;
        Vector3 targetScale = UIparam.CardSelectScale;
        Quaternion startRot = card.rotation;
        // Рандомный лёгкий поворот.
        Quaternion targetRot = startRot * Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(-RandomTiltDegrees, RandomTiltDegrees));

        float elapsed = 0f;
        while (elapsed < MoveDurationSeconds)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / MoveDurationSeconds);
            // Плавная кривая (ease-out).
            t = 1f - Mathf.Pow(1f - t, 3f);

            card.position = Vector3.Lerp(startPos, targetPos, t);
            card.localScale = Vector3.Lerp(startScale, targetScale, t);
            card.rotation = Quaternion.Lerp(startRot, targetRot, t);
            yield return null;
        }

        card.position = targetPos;
        card.localScale = targetScale;
        card.rotation = targetRot;
    }
}
