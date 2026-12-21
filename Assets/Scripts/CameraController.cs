using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class CameraController : MonoBehaviour
{
	public Vector2 moveInput;
	public float speed;
	public AudioClip[] songs;
	private AudioSource music;
	private InputSystem_Actions controls;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
	
	void Awake(){
		music = GetComponent<AudioSource>();
		controls = new InputSystem_Actions();
	}
	
	public void OnEnable(){
		controls.Player.Enable();
		controls.Player.Quit.performed += OnQuitTriggered;
	}

    // Update is called once per frame
    void Update()
    {
        moveInput = controls.Player.Move.ReadValue<Vector2>();
		transform.Translate(Vector3.up * moveInput.y * Time.deltaTime * speed);
		transform.Translate(Vector3.right * moveInput.x * Time.deltaTime * speed);
		if (transform.position.y > 5f){
			transform.position = new Vector3(transform.position.x, 5f, transform.position.z);
		}
		else if (transform.position.y < -5f){
			transform.position = new Vector3(transform.position.x, -5f, transform.position.z);
		}
		if (transform.position.x > 1f){
			transform.position = new Vector3(1f, transform.position.y, transform.position.z);
		}
		else if (transform.position.x < -1f){
			transform.position = new Vector3(-1f, transform.position.y, transform.position.z);
		}
    }
	
	public void playSong(int index){
		music.Stop();
		music.clip = songs[index];
		music.Play();
	}
	
	private void OnQuitTriggered(InputAction.CallbackContext context){
		Application.Quit();
	}
}
