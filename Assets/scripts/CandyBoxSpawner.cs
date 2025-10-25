using UnityEngine;
using UnityEngine.EventSystems;

public class CandyBoxSpawner : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public string candyPrefabName; // Nome do prefab dentro de Resources/Decos
    private GameObject spawnedCandy;
    private RectTransform canvasRect;

    void Start()
    {
        // Pega referência ao Canvas principal
        canvasRect = GameObject.Find("Canvas").GetComponent<RectTransform>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        GameObject prefab = Resources.Load<GameObject>("candies/" + candyPrefabName);
        if (prefab != null)
        {
            spawnedCandy = Instantiate(prefab, canvasRect);
            UpdateDecoPosition(eventData);
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (spawnedCandy != null)
        {
            UpdateDecoPosition(eventData);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (spawnedCandy != null)
        {
            Child[] children = GameObject.FindObjectsOfType<Child>();
            foreach (Child child in children)
            {
                child.CheckCollisionWithCandy(spawnedCandy);
            }
            Destroy(spawnedCandy);
        }
    }

    private void UpdateDecoPosition(PointerEventData eventData)
    {
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, eventData.position, eventData.pressEventCamera, out localPoint);
        spawnedCandy.GetComponent<RectTransform>().anchoredPosition = localPoint;
    }
}
