using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
	public int player;
	public Grid grid;
	public GameObject[] white;
	public GameObject[] black;
	public GameObject openPrefab;
	public GameObject moveButton;
	public CameraController cam;
	private Vector3 posCheck;
	private List<Vector3> positions;
	private GameObject selected;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = 1;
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
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame && !(EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())){
			RaycastHit2D hit = Physics2D.GetRayIntersection(Camera.main.ScreenPointToRay(Pointer.current.position.ReadValue()));
            if (hit.collider != null){
                Debug.Log("Hit: " + hit.collider.gameObject.name);
				if (player == 1 && hit.collider.CompareTag("White")){
					if (selected == null){
						posCheck = positions[Array.IndexOf(white, hit.collider.gameObject)];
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
						selected = hit.collider.gameObject;
					}
				}
				else if (hit.collider.gameObject.CompareTag("Open")){
					selected.transform.position = grid.GetCellCenterWorld(grid.WorldToCell(hit.transform.position));
					moveButton.SetActive(true);
				}
            }
			else if (selected != null){
				selected.transform.position = grid.GetCellCenterWorld(grid.WorldToCell(new Vector3(posCheck.x, posCheck.y, posCheck.z)));
				selected = null;
				moveButton.SetActive(false);
				foreach (GameObject open in GameObject.FindGameObjectsWithTag("Open")){
					Destroy(open);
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
		selected = null;
		moveButton.SetActive(false);
		foreach (GameObject open in GameObject.FindGameObjectsWithTag("Open")){
			Destroy(open);
		}
	}
	
}
