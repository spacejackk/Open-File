using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections.Generic;

public class PieceManager : MonoBehaviour
{
	public float hp;
	public float maxHp;
	public float attackBuff;
	public TMP_Text buffText;
	public List<Vector2> attackpos;
	public Sprite[] sprites;
	public SpriteRenderer sprite;
	private GameObject hpBar;
	private Transform hpTrans;
	private BoxCollider2D collide;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
		attackBuff = 1.0f;
        sprite = GetComponent<SpriteRenderer>();
		collide = GetComponent<BoxCollider2D>();
		hpBar = transform.Find("Max").gameObject;
		hpTrans = transform.Find("Max/HP");
		buffText = transform.Find("Max/Canvas/Buff").gameObject.GetComponent<TMP_Text>();
		buffText.text = attackBuff + "x Atck";
		if (gameObject.name.Contains("Pawn")){
			maxHp = 50f;
			attackpos.Add(new Vector2(1.44f, 0f));
			attackpos.Add(new Vector2(-1.44f, 0f));
			attackpos.Add(new Vector2(0f, 1.44f));
			attackpos.Add(new Vector2(0f, -1.44f));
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
		sprite.sprite = sprites[0];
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
		buffText.text = "x" + attackBuff + " Atck";
		if (hp <= 0f){
			Destroy(gameObject);
		}
		
    }
}
