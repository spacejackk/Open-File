using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class GameManager : MonoBehaviour
{
	public int player;
	public int attack;
	public string mode;
	public bool paused;
	public Grid grid;
	public GameObject[] white;
	public GameObject[] black;
	public GameObject openPrefab;
	public GameObject attackPrefab;
	public GameObject healPrefab;
	public GameObject buffPrefab;
	public GameObject selected;
	public CameraController cam;
	public UIManager ui;
	private GameObject atckParent;
	private Vector3 posCheck;
	private List<Vector3> positions;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
		Screen.SetResolution(1920, 1080, FullScreenMode.FullScreenWindow);
        paused = true;
		cam.playSong(0);
    }

    // Update is called once per frame
    void Update()
    {
		if (paused == false && Mouse.current != null){
			if (mode == "move"){
				if (Mouse.current.leftButton.wasPressedThisFrame && !(EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())){
					RaycastHit2D hit = Physics2D.GetRayIntersection(Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue()));
					if (hit.collider != null){
						Debug.Log("Hit: " + hit.collider.gameObject.name);
						if (selected == null){
							if (player == 1 && hit.collider.CompareTag("White")){
								posCheck = positions[Array.IndexOf(white, hit.collider.gameObject)];
								if (hit.collider.gameObject.GetComponent<PieceManager>().dead == false){
									selected = hit.collider.gameObject;
								}
							}
							else if (player == 2 && hit.collider.CompareTag("Black")){
								posCheck = positions[Array.IndexOf(black, hit.collider.gameObject)];
								if (hit.collider.gameObject.GetComponent<PieceManager>().dead == false){
									selected = hit.collider.gameObject;
								}
							}
							if (selected != null){
								if (hit.collider.gameObject.name.Contains("Pawn") || hit.collider.gameObject.name.Contains("King")){
									spawnBehind(openPrefab, posCheck.x, posCheck.y, 0.001f);
									spawnBehind(openPrefab, posCheck.x, posCheck.y + 1.44f, 0.001f);
									spawnBehind(openPrefab, posCheck.x + 1.44f, posCheck.y + 1.44f, 0.001f);
									spawnBehind(openPrefab, posCheck.x - 1.44f, posCheck.y + 1.44f, 0.001f);
									spawnBehind(openPrefab, posCheck.x + 1.44f, posCheck.y, 0.001f);
									spawnBehind(openPrefab, posCheck.x - 1.44f, posCheck.y, 0.001f);
									spawnBehind(openPrefab, posCheck.x, posCheck.y - 1.44f, 0.001f);
									spawnBehind(openPrefab, posCheck.x + 1.44f, posCheck.y - 1.44f, 0.001f);
									spawnBehind(openPrefab, posCheck.x - 1.44f, posCheck.y - 1.44f, 0.001f);
								}
								else if (hit.collider.gameObject.name.Contains("Knight")){
									spawnBehind(openPrefab, posCheck.x, posCheck.y, 0.001f);
									spawnBehind(openPrefab, posCheck.x, posCheck.y + 1.44f, 0.001f);
									spawnBehind(openPrefab, posCheck.x + 1.44f, posCheck.y + 1.44f, 0.001f);
									spawnBehind(openPrefab, posCheck.x - 1.44f, posCheck.y + 1.44f, 0.001f);
									spawnBehind(openPrefab, posCheck.x + 1.44f, posCheck.y, 0.001f);
									spawnBehind(openPrefab, posCheck.x - 1.44f, posCheck.y, 0.001f);
									spawnBehind(openPrefab, posCheck.x, posCheck.y - 1.44f, 0.001f);
									spawnBehind(openPrefab, posCheck.x + 1.44f, posCheck.y - 1.44f, 0.001f);
									spawnBehind(openPrefab, posCheck.x - 1.44f, posCheck.y - 1.44f, 0.001f);
									spawnBehind(openPrefab, posCheck.x, posCheck.y + 2.88f, 0.001f);
									spawnBehind(openPrefab, posCheck.x + 1.44f, posCheck.y + 2.88f, 0.001f);
									spawnBehind(openPrefab, posCheck.x - 1.44f, posCheck.y + 2.88f, 0.001f);
									spawnBehind(openPrefab, posCheck.x, posCheck.y - 2.88f, 0.001f);
									spawnBehind(openPrefab, posCheck.x + 1.44f, posCheck.y - 2.88f, 0.001f);
									spawnBehind(openPrefab, posCheck.x - 1.44f, posCheck.y - 2.88f, 0.001f);
									spawnBehind(openPrefab, posCheck.x + 2.88f, posCheck.y, 0.001f);
									spawnBehind(openPrefab, posCheck.x + 2.88f, posCheck.y + 1.44f, 0.001f);
									spawnBehind(openPrefab, posCheck.x + 2.88f, posCheck.y - 1.44f, 0.001f);
									spawnBehind(openPrefab, posCheck.x - 2.88f, posCheck.y, 0.001f);
									spawnBehind(openPrefab, posCheck.x - 2.88f, posCheck.y + 1.44f, 0.001f);
									spawnBehind(openPrefab, posCheck.x - 2.88f, posCheck.y - 1.44f, 0.001f);
								}
								else if (hit.collider.gameObject.name.Contains("Bishop")){
									Instantiate(openPrefab, grid.GetCellCenterWorld(grid.WorldToCell(new Vector3(posCheck.x, posCheck.y, posCheck.z))), openPrefab.transform.rotation);
									for (float i = 1.44f; posCheck.x + i < 10f && posCheck.y + i < 10f; i += 1.44f){
										spawnBehind(openPrefab, posCheck.x + i, posCheck.y + i, 0.001f);
									}
									for (float i = 1.44f; posCheck.x - i > -10f && posCheck.y + i < 10f; i += 1.44f){
										spawnBehind(openPrefab, posCheck.x - i, posCheck.y + i, 0.001f);
									}
									for (float i = 1.44f; posCheck.x + i < 10f && posCheck.y - i > -10f; i += 1.44f){
										spawnBehind(openPrefab, posCheck.x + i, posCheck.y - i, 0.001f);
									}
									for (float i = 1.44f; posCheck.x - i > -10f && posCheck.y - i > -10f; i += 1.44f){
										spawnBehind(openPrefab, posCheck.x - i, posCheck.y - i, 0.001f);
									}
								}
								else if (hit.collider.gameObject.name.Contains("Rook")){
									Instantiate(openPrefab, grid.GetCellCenterWorld(grid.WorldToCell(new Vector3(posCheck.x, posCheck.y, posCheck.z))), openPrefab.transform.rotation);
									for (float i = 1.44f; posCheck.x + i < 10f; i += 1.44f){
										spawnBehind(openPrefab, posCheck.x + i, posCheck.y, 0.001f);
									}
									for (float i = 1.44f; posCheck.x - i > -10f; i += 1.44f){
										spawnBehind(openPrefab, posCheck.x - i, posCheck.y, 0.001f);
									}
									for (float i = 1.44f; posCheck.y + i < 10f; i += 1.44f){
										spawnBehind(openPrefab, posCheck.x, posCheck.y + i, 0.001f);
									}
									for (float i = 1.44f; posCheck.y - i > -10f; i += 1.44f){
										spawnBehind(openPrefab, posCheck.x, posCheck.y - i, 0.001f);
									}
								}
								else if (hit.collider.gameObject.name.Contains("Queen")){
									Instantiate(openPrefab, grid.GetCellCenterWorld(grid.WorldToCell(new Vector3(posCheck.x, posCheck.y, posCheck.z))), openPrefab.transform.rotation);
									for (float i = 1.44f; posCheck.x + i < 10f && posCheck.y + i < 10f; i += 1.44f){
										spawnBehind(openPrefab, posCheck.x + i, posCheck.y + i, 0.001f);
									}
									for (float i = 1.44f; posCheck.x - i > -10f && posCheck.y + i < 10f; i += 1.44f){
										spawnBehind(openPrefab, posCheck.x - i, posCheck.y + i, 0.001f);
									}
									for (float i = 1.44f; posCheck.x + i < 10f && posCheck.y - i > -10f; i += 1.44f){
										spawnBehind(openPrefab, posCheck.x + i, posCheck.y - i, 0.001f);
									}
									for (float i = 1.44f; posCheck.x - i > -10f && posCheck.y - i > -10f; i += 1.44f){
										spawnBehind(openPrefab, posCheck.x - i, posCheck.y - i, 0.001f);
									}
									for (float i = 1.44f; posCheck.x + i < 10f; i += 1.44f){
										spawnBehind(openPrefab, posCheck.x + i, posCheck.y, 0.001f);
									}
									for (float i = 1.44f; posCheck.x - i > -10f; i += 1.44f){
										spawnBehind(openPrefab, posCheck.x - i, posCheck.y, 0.001f);
									}
									for (float i = 1.44f; posCheck.y + i < 10f; i += 1.44f){
										spawnBehind(openPrefab, posCheck.x, posCheck.y + i, 0.001f);
									}
									for (float i = 1.44f; posCheck.y - i > -10f; i += 1.44f){
										spawnBehind(openPrefab, posCheck.x, posCheck.y - i, 0.001f);
									}
								}
							}
						}
						else if (hit.collider.gameObject.CompareTag("Open")){
							selected.transform.position = grid.GetCellCenterWorld(grid.WorldToCell(hit.transform.position));
							ui.goButton.SetActive(true);
						}
					}
					else if (selected != null){
						selected.transform.position = grid.GetCellCenterWorld(grid.WorldToCell(new Vector3(posCheck.x, posCheck.y, posCheck.z)));
						selected = null;
						ui.goButton.SetActive(false);
						foreach (GameObject open in GameObject.FindGameObjectsWithTag("Open")){
							Destroy(open);
						}
					}
				}
			}
			else if (mode == "attack"){
				Vector2 mousePos = Camera.main.ScreenToWorldPoint(Pointer.current.position.ReadValue());
				Vector2 offset = mousePos - (Vector2)selected.transform.position;
				if (attack != 0){
					//left
					if (Mathf.Abs(offset.x) > Mathf.Abs(offset.y) && offset.x < 0){
						atckParent.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
						atckParent.transform.position = new Vector3(posCheck.x - 1.44f, posCheck.y, 0.001f);
					}
					//right
					else if (Mathf.Abs(offset.x) > Mathf.Abs(offset.y) && offset.x > 0){
						atckParent.transform.rotation = Quaternion.Euler(0f, 0f, -90f);
						atckParent.transform.position = new Vector3(posCheck.x + 1.44f, posCheck.y, 0.001f);
					}
					//down
					else if (offset.y < 0){
						atckParent.transform.rotation = Quaternion.Euler(0f, 0f, 180f);
						atckParent.transform.position = new Vector3(posCheck.x, posCheck.y - 1.44f, 0.001f);
					}
					//up
					else if (offset.y > 0){
						atckParent.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
						atckParent.transform.position = new Vector3(posCheck.x, posCheck.y + 1.44f, 0.001f);
					}
					foreach (Transform atck in atckParent.transform){
						if (atck.position.x < -10f || atck.position.x > 10f || atck.position.y < -10f || atck.position.y > 10f){
							atck.gameObject.SetActive(false);
						}
						else{
							atck.gameObject.SetActive(true);
						}
					}
				}
				if (Mouse.current.rightButton.wasPressedThisFrame && !(EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())){
					if (attack != 0){
						hitPlayer();
					}
				}
			}
        }
    }
	
	public void startGame(){
		player = 1;
		mode = "move";
		paused = false;
		positions = new List<Vector3>();
		foreach (GameObject piece in white){
			piece.transform.position = grid.GetCellCenterWorld(grid.WorldToCell(piece.transform.position));
		}
		foreach (GameObject piece in black){
			piece.transform.position = grid.GetCellCenterWorld(grid.WorldToCell(piece.transform.position));
		}
		foreach (GameObject piece in white){
			positions.Add(piece.transform.position);
		}
		posCheck = Vector3.zero;
		cam.playSong(1);
	}
	
	void spawnBehind(GameObject prefab, float x, float y, float offset){
		Vector3 pos = grid.GetCellCenterWorld(grid.WorldToCell(new Vector3(x, y, 0)));
		pos.z += offset;
		Instantiate(prefab, pos, prefab.transform.rotation);
	}
	
	public void recheckPos(){
		bool check = false;
		if (player == 1){
			foreach (GameObject piece in white){
				positions[Array.IndexOf(white, piece)] = piece.transform.position;
			}
			foreach (Vector2 atck in selected.GetComponent<PieceManager>().attackpos){
				if (grid.WorldToCell(black[4].transform.position) == grid.WorldToCell(new Vector3(selected.transform.position.x + atck.x, selected.transform.position.y + atck.y, 0.001f))){
					check = true;
				}
			}
		}
		else if (player == 2){
			foreach (GameObject piece in black){
				positions[Array.IndexOf(black, piece)] = piece.transform.position;
			}
			foreach (Vector2 atck in selected.GetComponent<PieceManager>().attackpos){
				if (grid.WorldToCell(white[4].transform.position) == grid.WorldToCell(new Vector3(selected.transform.position.x + atck.x, selected.transform.position.y + atck.y, 0.001f))){
					check = true;
				}
			}
		}
		foreach (GameObject open in GameObject.FindGameObjectsWithTag("Open")){
			Destroy(open);
		}
		if (check == false){
			foreach (GameObject atcks in ui.pieceAttacks){
				if (selected.name.Contains(atcks.name)){
					atcks.SetActive(true);
				}
			}
			ui.skipButton.SetActive(true);
			mode = "attack";
		}
		else{
			selected.GetComponent<PieceManager>().vulnerable = true;
			if (player == 1){
				ui.StartCoroutine(ui.cutInAnim("black"));
			}
			else if (player == 2){
				ui.StartCoroutine(ui.cutInAnim("white"));
			}
		}
	}
	
	public void attackSpace(int type){
		attack = type;
		posCheck = selected.transform.position;
		DestroyImmediate(atckParent);
		if (type != 0){
			atckParent = new GameObject("Attack Spaces");
			atckParent.transform.position = posCheck;
			if (selected.name.Contains("Pawn")){
				if (type == 1){
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y, 0.001f);
				}
				else if (type == 2){
					spawnBehind(attackPrefab, selected.transform.position.x + 1.44f, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 1.44f, selected.transform.position.y, 0.001f);
				}
				else if (type == 3){
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 1.44f, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 1.44f, selected.transform.position.y, 0.001f);
				}
			}
			else if (selected.name.Contains("Knight")){
				if (type == 1){
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y + 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 1.44f, selected.transform.position.y + 1.44f, 0.001f);
				}
				else if (type == 2 || type == 3){
					spawnBehind(buffPrefab, selected.transform.position.x + 1.44f, selected.transform.position.y + 1.44f, 0.001f);
					spawnBehind(buffPrefab, selected.transform.position.x - 1.44f, selected.transform.position.y + 1.44f, 0.001f);
					spawnBehind(buffPrefab, selected.transform.position.x + 2.88f, selected.transform.position.y, 0.001f);
					spawnBehind(buffPrefab, selected.transform.position.x - 2.88f, selected.transform.position.y, 0.001f);
				}
				foreach (GameObject buff in GameObject.FindGameObjectsWithTag("Buff")){
					buff.transform.SetParent(atckParent.transform);
				}
			}
			else if (selected.name.Contains("Bishop")){
				if (type == 1){
					spawnBehind(attackPrefab, selected.transform.position.x + 1.44f, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 1.44f, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 2.88f, selected.transform.position.y + 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 2.88f, selected.transform.position.y + 1.44f, 0.001f);
				}
				else if (type == 2){
					spawnBehind(attackPrefab, selected.transform.position.x + 1.44f, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 2.88f, selected.transform.position.y + 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 4.32f, selected.transform.position.y + 2.88f, 0.001f);
				}
				else if (type == 3){
					spawnBehind(healPrefab, selected.transform.position.x + 1.44f, selected.transform.position.y, 0.001f);
					spawnBehind(healPrefab, selected.transform.position.x - 1.44f, selected.transform.position.y, 0.001f);
					spawnBehind(healPrefab, selected.transform.position.x + 1.44f, selected.transform.position.y - 2.88f, 0.001f);
					spawnBehind(healPrefab, selected.transform.position.x - 1.44f, selected.transform.position.y - 2.88f, 0.001f);
				}
				foreach (GameObject heal in GameObject.FindGameObjectsWithTag("Heal")){
					heal.transform.SetParent(atckParent.transform);
				}
			}
			//fix
			else if (selected.name.Contains("Rook")){
				if (type == 1){
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y + 4.32f, 0.001f);
				}
				else if (type == 2){
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y + 2.88f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 4.32f, selected.transform.position.y - 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 4.32f, selected.transform.position.y - 1.44f, 0.001f);
				}
				else if (type == 3){
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y + 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y + 2.88f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y + 4.32f, 0.001f);
				}
			}
			else if (selected.name.Contains("Queen")){
				if (type == 1){
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 1.44f, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 1.44f, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y + 1.44f, 0.001f);
				}
				else if (type == 2){
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y + 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y + 2.88f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 2.88f, selected.transform.position.y - 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 4.32f, selected.transform.position.y - 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 2.88f, selected.transform.position.y - 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 4.32f, selected.transform.position.y - 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 1.44f, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 2.88f, selected.transform.position.y + 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 4.32f, selected.transform.position.y + 2.88f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 1.44f, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 2.88f, selected.transform.position.y + 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 4.32f, selected.transform.position.y + 2.88f, 0.001f);
				}
				else if (type == 3){
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 1.44f, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 1.44f, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y - 2.88f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 1.44f, selected.transform.position.y - 2.88f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 1.44f, selected.transform.position.y - 2.88f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 1.44f, selected.transform.position.y - 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 1.44f, selected.transform.position.y - 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y + 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y - 4.32f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 2.88f, selected.transform.position.y - 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 2.88f, selected.transform.position.y - 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 2.88f, selected.transform.position.y + 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 2.88f, selected.transform.position.y + 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 2.88f, selected.transform.position.y - 4.32f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 2.88f, selected.transform.position.y - 4.32f, 0.001f);
				}
			}
			else if (selected.name.Contains("King")){
				if (type == 1){
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y, 0.001f);
				}
				else if (type == 2){
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 1.44f, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 1.44f, selected.transform.position.y, 0.001f);
				}
				else if (type == 3){
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 1.44f, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 1.44f, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y - 2.88f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 1.44f, selected.transform.position.y - 2.88f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 1.44f, selected.transform.position.y - 2.88f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 1.44f, selected.transform.position.y - 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 1.44f, selected.transform.position.y - 1.44f, 0.001f);
				}
			}
			foreach (GameObject atck in GameObject.FindGameObjectsWithTag("Attack")){
				atck.transform.SetParent(atckParent.transform);
			}
		}
	}
	
	public void hitPlayer(){
		Debug.Log("Successfully attacked!");
		float hurt = 0f;
		string type = "attack";
		if (selected.name.Contains("Pawn")){
			if (attack == 1){
				hurt += 5f;
			}
			else if (attack == 2){
				hurt += 3f;
			}
			else if (attack == 2){
				hurt += 2f;
			}
		}
		else if (selected.name.Contains("Knight")){
			if (attack == 1){
				hurt += 7f;
			}
			else{
				type = "buff";
			}
		}
		else if (selected.name.Contains("Bishop")){
			if (attack == 1){
				hurt += 4f;
			}
			else if (attack == 2){
				hurt += 5f;
			}
			else if (attack == 3){
				hurt -= 10f;
				type = "heal";
			}
		}
		else if (selected.name.Contains("Rook")){
			if (attack == 1){
				hurt += 8f;
			}
			else if (attack == 2){
				hurt += 7f;
			}
			else if (attack == 3){
				hurt += 5f;
			}
		}
		else if (selected.name.Contains("Queen")){
			if (attack == 1){
				hurt += 10f;
			}
			else if (attack == 2){
				hurt += 7f;
			}
			else if (attack == 3){
				hurt += 8f;
			}
		}
		else if (selected.name.Contains("King")){
			if (attack == 1){
				hurt += 3f;
			}
			else if (attack == 2){
				hurt += 3f;
			}
			else if (attack == 3){
				hurt += 2f;
			}
		}
		StartCoroutine(pieceAnim(type, hurt));
	}
	
	public void nextPlayer(){
		mode = "move";
		selected = null;
		ui.skipButton.SetActive(false);
		attack = 0;
		if (player == 1){
			if (black[4].GetComponent<PieceManager>().dead == true){
				ui.StartCoroutine(ui.winScreen("white"));
				cam.playSong(2);
			}
			player = 2;
			positions = new List<Vector3>();
			foreach (GameObject piece in black){
				positions.Add(piece.transform.position);
				PieceManager pieceManager = piece.GetComponent<PieceManager>();
				if (pieceManager.vulnerable == true){
					pieceManager.vulnerable = false;
					selected = piece;
					mode = "attack";
				}
			}
		}
		else if (player == 2){
			if (white[4].GetComponent<PieceManager>().dead == true){
				ui.StartCoroutine(ui.winScreen("black"));
				cam.playSong(2);
			}
			player = 1;
			positions = new List<Vector3>();
			foreach (GameObject piece in white){
				positions.Add(piece.transform.position);
				PieceManager pieceManager = piece.GetComponent<PieceManager>();
				if (pieceManager.vulnerable == true && pieceManager.dead == false){
					pieceManager.vulnerable = false;
					selected = piece;
					mode = "attack";
				}
			}
		}
		foreach (GameObject atck in GameObject.FindGameObjectsWithTag("Attack")){
			Destroy(atck);
		}
		foreach (GameObject heal in GameObject.FindGameObjectsWithTag("Heal")){
			Destroy(heal);
		}
		foreach (GameObject buff in GameObject.FindGameObjectsWithTag("Buff")){
			Destroy(buff);
		}
		foreach (GameObject atckSet in ui.pieceAttacks){
			atckSet.SetActive(false);
		}
		if (mode == "attack"){
			foreach (GameObject atcks in ui.pieceAttacks){
				if (selected.name.Contains(atcks.name)){
					atcks.SetActive(true);
				}
			}
			ui.skipButton.SetActive(true);
		}
	}
	
	private IEnumerator pieceAnim(string type, float hurt){
		paused = true;
		PieceManager pieceManager = selected.GetComponent<PieceManager>();
		pieceManager.sprite.sprite = pieceManager.sprites[1];
		if (type == "attack"){
			foreach (GameObject atck in GameObject.FindGameObjectsWithTag("Attack")){
				BoxCollider2D atckCollider = atck.GetComponent<BoxCollider2D>();
				Bounds atckBounds = atckCollider.bounds;
				atckCollider.enabled = false;
				Collider2D atcked = Physics2D.OverlapBox(atckBounds.center, atckBounds.size, atck.transform.eulerAngles.z);
				if (atcked != null){
					PieceManager atckedManager = atcked.GetComponent<PieceManager>();
					if (atckedManager.vulnerable == true){
						atckedManager.hp = 0f;
					}
					else{
						atckedManager.hp -= hurt * pieceManager.attackBuff;
					}
					atcked.GetComponent<SpriteRenderer>().color = Color.red;
				}
				atckCollider.enabled = true;
			}
		}
		else if (type == "buff"){
			foreach (GameObject buff in GameObject.FindGameObjectsWithTag("Buff")){
				BoxCollider2D buffCollider = buff.GetComponent<BoxCollider2D>();
				Bounds buffBounds = buffCollider.bounds;
				buffCollider.enabled = false;
				Collider2D buffed = Physics2D.OverlapBox(buffBounds.center, buffBounds.size, buff.transform.eulerAngles.z);
				if (buffed != null){
					PieceManager pieceScript = buffed.GetComponent<PieceManager>();
					if (attack == 2){
						pieceScript.attackBuff += 0.5f;
					}
					else if (attack == 3){
						pieceScript.attackBuff -= 0.5f;
					}
					buffed.GetComponent<SpriteRenderer>().color = Color.blue;
				}
				buffCollider.enabled = true;
			}
		}
		else if (type == "heal"){
			foreach (GameObject heal in GameObject.FindGameObjectsWithTag("Heal")){
				BoxCollider2D healCollider = heal.GetComponent<BoxCollider2D>();
				Bounds healBounds = healCollider.bounds;
				healCollider.enabled = false;
				Collider2D healed = Physics2D.OverlapBox(healBounds.center, healBounds.size, heal.transform.eulerAngles.z);
				if (healed != null){
					healed.GetComponent<PieceManager>().hp -= hurt;
					healed.GetComponent<SpriteRenderer>().color = Color.green;
				}
				healCollider.enabled = true;
			}
		}
		yield return new WaitForSeconds(0.5f);
		pieceManager.sprite.sprite = pieceManager.sprites[0];
		foreach (GameObject piece in white){
			piece.GetComponent<SpriteRenderer>().color = Color.white;
		}
		foreach (GameObject piece in black){
			piece.GetComponent<SpriteRenderer>().color = Color.white;
		}
		paused = false;
		nextPlayer();
	}
}
