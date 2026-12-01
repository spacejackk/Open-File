using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
	public int player;
	public int attack;
	public string mode;
	public Grid grid;
	public GameObject[] white;
	public GameObject[] black;
	public GameObject openPrefab;
	public GameObject attackPrefab;
	public GameObject selected;
	public CameraController cam;
	public UIManager ui;
	private GameObject atckParent;
	private Vector3 posCheck;
	private List<Vector3> positions;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = 1;
		mode = "move";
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
    }

    // Update is called once per frame
    void Update()
    {
		if (Mouse.current != null){
			if (mode == "move"){
				if (Mouse.current.leftButton.wasPressedThisFrame && !(EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())){
					RaycastHit2D hit = Physics2D.GetRayIntersection(Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue()));
					if (hit.collider != null){
						Debug.Log("Hit: " + hit.collider.gameObject.name);
						if (selected == null){
							if (player == 1 && hit.collider.CompareTag("White")){
								posCheck = positions[Array.IndexOf(white, hit.collider.gameObject)];
								selected = hit.collider.gameObject;
							}
							else if (player == 2 && hit.collider.CompareTag("Black")){
								posCheck = positions[Array.IndexOf(black, hit.collider.gameObject)];
								selected = hit.collider.gameObject;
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
						foreach (GameObject atck in GameObject.FindGameObjectsWithTag("Attack")){
							atckParent.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
							atckParent.transform.position = new Vector3(posCheck.x - 1.44f, posCheck.y, 0.001f);
						}
					}
					//right
					else if (Mathf.Abs(offset.x) > Mathf.Abs(offset.y) && offset.x > 0){
						foreach (GameObject atck in GameObject.FindGameObjectsWithTag("Attack")){
							atckParent.transform.rotation = Quaternion.Euler(0f, 0f, -90f);
							atckParent.transform.position = new Vector3(posCheck.x + 1.44f, posCheck.y, 0.001f);
						}
					}
					//down
					else if (offset.y < 0){
						foreach (GameObject atck in GameObject.FindGameObjectsWithTag("Attack")){
							atckParent.transform.rotation = Quaternion.Euler(0f, 0f, 180f);
							atckParent.transform.position = new Vector3(posCheck.x, posCheck.y - 1.44f, 0.001f);
						}
					}
					//up
					else if (offset.y > 0){
						foreach (GameObject atck in GameObject.FindGameObjectsWithTag("Attack")){
							atckParent.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
							atckParent.transform.position = new Vector3(posCheck.x, posCheck.y + 1.44f, 0.001f);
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
	
	void spawnBehind(GameObject prefab, float x, float y, float offset){
		Vector3 pos = grid.GetCellCenterWorld(grid.WorldToCell(new Vector3(x, y, 0)));
		pos.z += offset;
		Instantiate(prefab, pos, prefab.transform.rotation);
	}
	
	public void recheckPos(){
		if (player == 1){
			foreach (GameObject piece in white){
				positions[Array.IndexOf(white, piece)] = piece.transform.position;
			}
		}
		else if (player == 2){
			foreach (GameObject piece in black){
				positions[Array.IndexOf(black, piece)] = piece.transform.position;
			}
		}
		mode = "attack";
		foreach (GameObject open in GameObject.FindGameObjectsWithTag("Open")){
			Destroy(open);
		}
		foreach (GameObject atcks in ui.pieceAttacks){
			if (selected.name.Contains(atcks.name)){
				atcks.SetActive(true);
			}
		}
		ui.skipButton.SetActive(true);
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
					spawnBehind(attackPrefab, selected.transform.position.x + 1.44f, selected.transform.position.y + 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 1.44f, selected.transform.position.y + 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 2.88f, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 2.88f, selected.transform.position.y, 0.001f);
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
					spawnBehind(attackPrefab, selected.transform.position.x - 1.44f, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 1.44f, selected.transform.position.y - 2.88f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 1.44f, selected.transform.position.y - 2.88f, 0.001f);
				}
				else if (type == 3){
					spawnBehind(attackPrefab, selected.transform.position.x + 1.44f, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 2.88f, selected.transform.position.y + 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 4.32f, selected.transform.position.y + 2.88f, 0.001f);
				}
			}
			else if (selected.name.Contains("Rook")){
				if (type == 1){
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y + 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y + 2.88f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y + 4.32f, 0.001f);
				}
				else if (type == 2){
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y + 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y + 2.88f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 1.44f, selected.transform.position.y - 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 2.88f, selected.transform.position.y - 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 4.32f, selected.transform.position.y - 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 1.44f, selected.transform.position.y - 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 2.88f, selected.transform.position.y - 1.44f, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 4.32f, selected.transform.position.y - 1.44f, 0.001f);
				}
			}
			else if (selected.name.Contains("Queen")){
				if (type == 1){
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x + 1.44f, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x - 1.44f, selected.transform.position.y, 0.001f);
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y + 1.44f, 0.001f);
				}
			}
			else if (selected.name.Contains("King")){
				if (type == 1){
					spawnBehind(attackPrefab, selected.transform.position.x, selected.transform.position.y, 0.001f);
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
		if (selected.name.Contains("Pawn")){
			if (attack == 1 || attack == 2 || attack == 3){
				hurt += 5f;
			}
		}
		else if (selected.name.Contains("Knight")){
			if (attack == 1){
				hurt += 7f;
			}
		}
		else if (selected.name.Contains("Bishop")){
			if (attack == 1){
				hurt += 3f;
			}
		}
		else if (selected.name.Contains("Rook")){
			if (attack == 1){
				hurt += 10f;
			}
		}
		else if (selected.name.Contains("Queen")){
			if (attack == 1){
				hurt += 13f;
			}
		}
		else if (selected.name.Contains("King")){
			if (attack == 1){
				hurt += 3f;
			}
		}
		foreach (GameObject atck in GameObject.FindGameObjectsWithTag("Attack")){
			BoxCollider2D atckCollider = atck.GetComponent<BoxCollider2D>();
			Bounds atckBounds = atckCollider.bounds;
			atckCollider.enabled = false;
			Collider2D atcked = Physics2D.OverlapBox(atckBounds.center, atckBounds.size, atck.transform.eulerAngles.z);
			if (atcked != null){
				atcked.GetComponent<PieceManager>().hp -= hurt;
			}
			atckCollider.enabled = true;
		}
		nextPlayer();
	}
	
	public void nextPlayer(){
		if (player == 1){
			player = 2;
			positions = new List<Vector3>();
			foreach (GameObject piece in black){
				positions.Add(piece.transform.position);
			}
		}
		else if (player == 2){
			player = 1;
			positions = new List<Vector3>();
			foreach (GameObject piece in white){
				positions.Add(piece.transform.position);
			}
		}
		foreach (GameObject atck in GameObject.FindGameObjectsWithTag("Attack")){
			Destroy(atck);
		}
		foreach (GameObject atckSet in ui.pieceAttacks){
			atckSet.SetActive(false);
		}
		ui.skipButton.SetActive(false);
		selected = null;
		attack = 0;
		mode = "move";
	}
}
