using UnityEngine;
using UnityEngine.InputSystem;

public class PieceManager : MonoBehaviour
{
	public float hp;
	public float maxHp;
	private GameObject hpBar;
	private Transform hpTrans;
	private BoxCollider2D collide;
	private SpriteRenderer sprite;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
		collide = GetComponent<BoxCollider2D>();
		hpBar = transform.Find("Max").gameObject;
		hpTrans = transform.Find("Max/HP");
		if (gameObject.name.Contains("Pawn")){
			maxHp = 50f;
		}
		else if (gameObject.name.Contains("Knight")){
			maxHp = 100f;
		}
		else if (gameObject.name.Contains("Bishop")){
			maxHp = 100f;
		}
		else if (gameObject.name.Contains("Rook")){
			maxHp = 150f;
		}
		else if (gameObject.name.Contains("Queen")){
			maxHp = 200f;
		}
		else if (gameObject.name.Contains("King")){
			maxHp = 1f;
		}
		hp = maxHp;
    }

    // Update is called once per frame
    void Update()
    {
        float fill = Mathf.Clamp01(hp / maxHp);
        hpTrans.localScale = new Vector3(fill, hpTrans.localScale.y, 1f);
		if (Pointer.current != null){
			Vector2 mousePos = Camera.main.ScreenToWorldPoint(Pointer.current.position.ReadValue());
			if (collide.OverlapPoint(mousePos)){
				hpBar.SetActive(true);
			}
			else{
				hpBar.SetActive(false);
			}
		}
		
    }
}
