using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using UnityEngine.UI;

public class UIManager : MonoBehaviour, IPointerClickHandler
{
	public GameObject goButton;
	public GameObject skipButton;
	public GameObject cutIn;
	public GameObject[] pieceAttacks;
	public Sprite[] cutInSprites;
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
		if (gameManager.paused == false){
			GameObject clicked = eventData.pointerCurrentRaycast.gameObject;
			if (clicked != null){
				Debug.Log("Clicked UI Image on Canvas: " + clicked.name);
				if (clicked.name.Contains("Go")){
					goButton.SetActive(false);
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
	
	public IEnumerator cutInAnim(string type){
		gameManager.paused = true;
		bool cutInPlaying = true;
		if (type == "check"){
			cutIn.GetComponent<Image>().sprite = cutInSprites[0];
		}
		while (cutInPlaying == true){
			cutInPlaying = false;
		}
		yield return new WaitForSeconds(0.3f);
		gameManager.paused = false;
		gameManager.nextPlayer();
	}
}
