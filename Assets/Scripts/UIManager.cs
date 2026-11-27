using UnityEngine;
using UnityEngine.EventSystems;

public class UIManager : MonoBehaviour, IPointerClickHandler
{
	public GameObject moveButton;
	public GameObject skipButton;
	public GameObject pawnAttacks;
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
				moveButton.SetActive(false);
                gameManager.recheckPos();
            }
			else if (clicked.name.Contains("Skip") && gameManager.mode == "attack"){
				gameManager.nextPlayer();
            }
			else if (clicked.name.Length == 1 && int.TryParse(clicked.name, out int digit)){
				int attack = int.Parse(clicked.name);
				if (gameManager.attack != attack){
					gameManager.attackSpace(attack);
				}
				else{
					gameManager.attackSpace(0);
				}
            }
        }
    }
}
