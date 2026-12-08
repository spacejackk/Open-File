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
		if (type == "check"){
			//cutIn.GetComponent<Image>().sprite = cutInSprites[0];
		}
		RectTransform rect = cutIn.GetComponent<RectTransform>();
        cutIn.transform.position = new Vector3(-((rect.rect.width * rect.lossyScale.x) / 2f), Screen.height / 2f, 0f);
		Vector3 target = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);
		while (Vector3.Distance(cutIn.transform.position, target) > 0.01f){
			cutIn.transform.position = Vector3.MoveTowards(cutIn.transform.position, target, 1500f * Time.deltaTime);
			yield return null;
		}
		cutIn.transform.position = target;
		yield return new WaitForSeconds(1f);
		target = new Vector3(Screen.width + ((rect.rect.width * rect.lossyScale.x) / 2f), Screen.height / 2f, 0f);
		while (Vector3.Distance(cutIn.transform.position, target) > 0.01f){
			cutIn.transform.position = Vector3.MoveTowards(cutIn.transform.position, target, 1500f * Time.deltaTime);
			yield return null;
		}
		cutIn.transform.position = new Vector3(-((rect.rect.width * rect.lossyScale.x) / 2f), Screen.height / 2f, 0f);
		gameManager.paused = false;
		gameManager.nextPlayer();
	}
}
