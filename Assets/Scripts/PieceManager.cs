using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections.Generic;

public class PieceManager : MonoBehaviour
{
	public float hp;
	public float maxHp;
	public float attackBuff;
	public bool dead;
	public bool vulnerable;
	public TMP_Text buffText;
	public List<Vector2> attackpos;
	public Sprite[] sprites;
	public SpriteRenderer sprite;
	public GameManager gameManager;
	private GameObject hpBar;
	private Transform hpTrans;
	private BoxCollider2D collide;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
		dead = false;
		vulnerable = false;
		attackBuff = 1.0f;
        sprite = GetComponent<SpriteRenderer>();
		collide = GetComponent<BoxCollider2D>();
		hpBar = transform.Find("Max").gameObject;
		hpTrans = transform.Find("Max/HP");
		buffText = transform.Find("Max/Canvas/Buff").gameObject.GetComponent<TMP_Text>();
		buffText.text = attackBuff + "x Atck";
		if (gameObject.name.Contains("Pawn")){
			maxHp = 100f;
			attackpos.Add(new Vector2(1.44f, 0f));
			attackpos.Add(new Vector2(-1.44f, 0f));
			attackpos.Add(new Vector2(0f, 1.44f));
			attackpos.Add(new Vector2(1.44f, 1.44f));
			attackpos.Add(new Vector2(-1.44f, 1.44f));
			attackpos.Add(new Vector2(0f, -1.44f));
			attackpos.Add(new Vector2(1.44f, -1.44f));
			attackpos.Add(new Vector2(-1.44f, -1.44f));
		}
		else if (gameObject.name.Contains("Knight")){
			maxHp = 100f;
			attackpos.Add(new Vector2(1.44f, 0f));
			attackpos.Add(new Vector2(2.88f, 0f));
			attackpos.Add(new Vector2(2.88f, -1.44f));
			attackpos.Add(new Vector2(-1.44f, 0f));
			attackpos.Add(new Vector2(-2.88f, 0f));
			attackpos.Add(new Vector2(-2.88f, 1.44f));
			attackpos.Add(new Vector2(0f, 1.44f));
			attackpos.Add(new Vector2(0f, 2.88f));
			attackpos.Add(new Vector2(1.44f, 2.88f));
			attackpos.Add(new Vector2(0f, -1.44f));
			attackpos.Add(new Vector2(0f, -2.88f));
			attackpos.Add(new Vector2(-1.44f, -2.88f));
		}
		else if (gameObject.name.Contains("Bishop")){
			maxHp = 100f;
			attackpos.Add(new Vector2(1.44f, 1.44f));
			attackpos.Add(new Vector2(2.88f, 2.88f));
			attackpos.Add(new Vector2(4.32f, 4.32f));
			attackpos.Add(new Vector2(-1.44f, 1.44f));
			attackpos.Add(new Vector2(-2.88f, 2.88f));
			attackpos.Add(new Vector2(-4.32f, 4.32f));
			attackpos.Add(new Vector2(1.44f, -1.44f));
			attackpos.Add(new Vector2(2.88f, -2.88f));
			attackpos.Add(new Vector2(4.32f, -4.32f));
			attackpos.Add(new Vector2(-1.44f, -1.44f));
			attackpos.Add(new Vector2(-2.88f, -2.88f));
			attackpos.Add(new Vector2(-4.32f, -4.32f));
		}
		else if (gameObject.name.Contains("Rook")){
			maxHp = 10f;
			attackpos.Add(new Vector2(1.44f, 0f));
			attackpos.Add(new Vector2(2.88f, 0f));
			attackpos.Add(new Vector2(4.32f, 0f));
			attackpos.Add(new Vector2(5.76f, 0f));
			attackpos.Add(new Vector2(-1.44f, 0f));
			attackpos.Add(new Vector2(-2.88f, 0f));
			attackpos.Add(new Vector2(-4.32f, 0f));
			attackpos.Add(new Vector2(-5.76f, 0f));
			attackpos.Add(new Vector2(0f, 1.44f));
			attackpos.Add(new Vector2(0f, 2.88f));
			attackpos.Add(new Vector2(0f, 4.32f));
			attackpos.Add(new Vector2(0f, 5.76f));
			attackpos.Add(new Vector2(0f, -1.44f));
			attackpos.Add(new Vector2(0f, -2.88f));
			attackpos.Add(new Vector2(0f, -4.32f));
			attackpos.Add(new Vector2(0f, -5.76f));
		}
		else if (gameObject.name.Contains("Queen")){
			maxHp = 100f;
			attackpos.Add(new Vector2(1.44f, 0f));
			attackpos.Add(new Vector2(2.88f, 0f));
			attackpos.Add(new Vector2(4.32f, 0f));
			attackpos.Add(new Vector2(-1.44f, 0f));
			attackpos.Add(new Vector2(-2.88f, 0f));
			attackpos.Add(new Vector2(-4.32f, 0f));
			attackpos.Add(new Vector2(0f, 1.44f));
			attackpos.Add(new Vector2(0f, 2.88f));
			attackpos.Add(new Vector2(0f, 4.32f));
			attackpos.Add(new Vector2(0f, -1.44f));
			attackpos.Add(new Vector2(0f, -2.88f));
			attackpos.Add(new Vector2(0f, -4.32f));
			attackpos.Add(new Vector2(1.44f, 1.44f));
			attackpos.Add(new Vector2(2.88f, 2.88f));
			attackpos.Add(new Vector2(4.32f, 4.32f));
			attackpos.Add(new Vector2(-1.44f, 1.44f));
			attackpos.Add(new Vector2(-2.88f, 2.88f));
			attackpos.Add(new Vector2(-4.32f, 4.32f));
			attackpos.Add(new Vector2(1.44f, -1.44f));
			attackpos.Add(new Vector2(2.88f, -2.88f));
			attackpos.Add(new Vector2(4.32f, -4.32f));
			attackpos.Add(new Vector2(-1.44f, -1.44f));
			attackpos.Add(new Vector2(-2.88f, -2.88f));
			attackpos.Add(new Vector2(-4.32f, -4.32f));
		}
		else if (gameObject.name.Contains("King")){
			maxHp = 1f;
			attackpos.Add(new Vector2(1.44f, 0f));
			attackpos.Add(new Vector2(-1.44f, 0f));
			attackpos.Add(new Vector2(0f, 1.44f));
			attackpos.Add(new Vector2(1.44f, 1.44f));
			attackpos.Add(new Vector2(-1.44f, 1.44f));
			attackpos.Add(new Vector2(0f, -1.44f));
			attackpos.Add(new Vector2(1.44f, -1.44f));
			attackpos.Add(new Vector2(-1.44f, -1.44f));
		}
		hp = maxHp;
		sprite.sprite = sprites[0];
    }

    // Update is called once per frame
    void Update()
    {
        float fill = Mathf.Clamp01(hp / maxHp);
        hpTrans.localScale = new Vector3(fill, hpTrans.localScale.y, 1f);
		if (Pointer.current != null && gameManager.paused == false){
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
			dead = true;
			sprite.sprite = sprites[2];
		}
		
    }
}
