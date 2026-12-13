using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Assets.Scripts.Model.param;
using Assets.Scripts.Model;
using Assets.Scripts.Model.paramTable;
using TMPro;
public class ViewCardWeapon : MonoBehaviour,IPointerClickHandler
{
    private Incident _incident;
    public Text Text;
    public TextMeshProUGUI TextCost;
    System.Action<Incident> callback;
    System.Action<Incident> refreshViewCallback;
    private List<Sprite> IconCardList;
    public Image SpriteIcon;
    void Start()
    {

    }

    public void OnPointerClick(PointerEventData eventData)
    {
        
        this.callback(this._incident);
        // Пересобираем раскладку карт: RefreshViewCard разложит все разыгранные
        // в этом ходу карты в центр стола со сдвигом.
        this.refreshViewCallback?.Invoke(this._incident);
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

    /// <summary>
    /// Совпадает ли карта с указанным инцидентом по ссылке (одна и та же карта).
    /// </summary>
    public bool IsSameIncident(Incident incident)
    {
        return ReferenceEquals(_incident, incident);
    }

    public bool MatchesIncident(Incident incident)
    {
        return incident != null && _incident != null
            && incident.GetName() == _incident.GetName()
            && incident.GetImageId() == _incident.GetImageId();
    }

    IEnumerator MoveCardToCenter(float offsetX)
    {
        Vector3 startPos = gameObject.transform.position;
        Vector3 targetPos = new Vector3(Screen.width * 0.5f + offsetX, Screen.height * 0.5f, startPos.z);
        Vector3 startScale = gameObject.transform.localScale;
        Vector3 targetScale = UIparam.CardSelectScale;
        Quaternion startRot = gameObject.transform.rotation;
        // Рандомный лёгкий поворот.
        Quaternion targetRot = startRot * Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(-8f, 8f));

        float duration = 0.3f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            // Плавная кривая (ease-out).
            t = 1f - Mathf.Pow(1f - t, 3f);

            gameObject.transform.position = Vector3.Lerp(startPos, targetPos, t);
            gameObject.transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            gameObject.transform.rotation = Quaternion.Lerp(startRot, targetRot, t);
            yield return null;
        }

        gameObject.transform.position = targetPos;
        gameObject.transform.localScale = targetScale;
        gameObject.transform.rotation = targetRot;
    }
    public void SetParam( List<Sprite> iconCardList, Incident incident)
    {
        Debug.Log("0602    Lid   " + incident.Name+"="+ incident.GetImageId());
        if (incident != null)
        {
            Text.text = incident.GetName().ToString() +(incident.Damage>0 ? " Damage: " + incident.Damage:"");
            
            TextCost.text = incident.Cost.ToString();

            var iconCard = gameObject.transform.GetChild(1);
            ViewIconCard viewIconCard = iconCard.GetComponent<ViewIconCard>();

            viewIconCard.SetParam(iconCardList, incident.GetImageId());
            
            this._incident = incident;
        }
    }
    /// <summary>
    /// Визуально помечает карту как разыгранную (приглушает её),
    /// чтобы игрок видел, какие карты уже потрачены в текущем ходу.
    /// </summary>
    public void SetPlayed(bool played)
    {
        Color color = played ? new Color(1f, 1f, 1f, 0.35f) : Color.white;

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
    }
    public void SetCallback(System.Action<Incident> Callback)
    {
        this.callback = Callback;
    }
    public void SetRefreshViewCallback(System.Action<Incident> RefreshViewCallback)
    {
        this.refreshViewCallback = RefreshViewCallback;
    }
}
