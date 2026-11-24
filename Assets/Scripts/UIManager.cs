using UnityEngine;
using UnityEngine.EventSystems;

public class UIManager : MonoBehaviour, IPointerClickHandler
{
	public GameManager gameManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
	
	public void OnPointerClick(PointerEventData eventData){
        GameObject clicked = eventData.pointerCurrentRaycast.gameObject;
        if (clicked != null){
            Debug.Log("Clicked UI Image on Canvas: " + clicked.name);
            if (clicked.name.Contains("Move")){
                gameManager.recheckPos();
            }
        }
    }
}
