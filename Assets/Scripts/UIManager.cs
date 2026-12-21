using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour, IPointerClickHandler
{
	public GameObject goButton;
	public GameObject skipButton;
	public GameObject cutIn;
	public GameObject mainMenu;
	public GameObject pauseMenu;
	public GameObject instructions;
	public GameObject controls;
	public GameObject back;
	public GameObject win;
	public GameObject[] pieceAttacks;
	public Sprite[] cutInSprites;
	public GameManager gameManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
		mainMenu.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
	
	public void OnPointerClick(PointerEventData eventData){
		GameObject clicked = eventData.pointerCurrentRaycast.gameObject;
		if (gameManager.paused == false){
			if (clicked != null){
				Debug.Log("Clicked UI Image on Canvas: " + clicked.name);
				if (clicked.name.Contains("Go")){
					goButton.SetActive(false);
					gameManager.recheckPos();
				}
				else if (clicked.name.Contains("Skip") && gameManager.mode == "attack"){
					gameManager.nextPlayer();
				}
				else if (clicked.name.Contains("Paused")){
					gameManager.paused = true;
					pauseMenu.SetActive(true);
				}
				else if (clicked.name.Contains("Instructions")){
					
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
		else{
			if (clicked.name.Contains("Start")){
				mainMenu.SetActive(false);
				gameManager.startGame();
			}
			else if (clicked.name.Contains("Instructions")){
				instructions.SetActive(true);
				back.SetActive(true);
				if (mainMenu.activeSelf == true){
					transform.Find("Title Menu/Main").gameObject.SetActive(false);
				}
				else if (pauseMenu.activeSelf == true){
					transform.Find("Pause Menu/Main").gameObject.SetActive(false);
				}
			}
			else if (clicked.name.Contains("Controls")){
				controls.SetActive(true);
				back.SetActive(true);
				if (mainMenu.activeSelf == true){
					transform.Find("Title Menu/Main").gameObject.SetActive(false);
				}
				else if (pauseMenu.activeSelf == true){
					transform.Find("Pause Menu/Main").gameObject.SetActive(false);
				}
			}
			else if (clicked.name.Contains("Back")){
				back.SetActive(false);
				if (mainMenu.activeSelf == true){
					if (instructions.activeSelf == true){
						instructions.SetActive(false);
					}
					else if (controls.activeSelf == true){
						controls.SetActive(false);
					}
					transform.Find("Title Menu/Main").gameObject.SetActive(true);
				}
				else if (pauseMenu.activeSelf == true){
					if (instructions.activeSelf == true){
						instructions.SetActive(false);
					}
					else if (controls.activeSelf == true){
						controls.SetActive(false);
					}
					transform.Find("Pause Menu/Main").gameObject.SetActive(true);
				}
			}
			else if (clicked.name.Contains("Paused")){
				gameManager.paused = false;
				instructions.SetActive(false);
				controls.SetActive(false);
				back.SetActive(false);
				pauseMenu.SetActive(false);
				transform.Find("Pause Menu/Main").gameObject.SetActive(true);
			}
			else if (clicked.name.Contains("Restart")){
				SceneManager.LoadScene(SceneManager.GetActiveScene().name);
			}
		}
    }
	
	public IEnumerator cutInAnim(string type){
		if (type == "white"){
			cutIn.GetComponent<Image>().sprite = cutInSprites[0];
		}
		else if (type == "black"){
			cutIn.GetComponent<Image>().sprite = cutInSprites[1];
		}
		gameManager.paused = true;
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
	
	public IEnumerator winScreen(string type){
		gameManager.paused = true;
		RectTransform rect = win.GetComponent<RectTransform>();
		win.transform.position = new Vector3(Screen.width / 2f, (rect.rect.height * rect.lossyScale.y) / 2f, 0f);
		Vector3 target = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f);
		if (type == "white"){
			transform.Find("Win/White").gameObject.SetActive(true);
		}
		else if (type == "black"){
			transform.Find("Win/Black").gameObject.SetActive(true);
		}
		while (Vector3.Distance(win.transform.position, target) > 0.01f){
			win.transform.position = Vector3.MoveTowards(win.transform.position, target, 1500f * Time.deltaTime);
			yield return null;
		}
		win.transform.position = target;
	}
}
