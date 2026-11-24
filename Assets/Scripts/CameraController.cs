using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class CameraController : MonoBehaviour
{
	public Vector2 moveInput;
	public float speed;
	private InputSystem_Actions controls;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
	
	void Awake(){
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
    }
	
	private void OnQuitTriggered(InputAction.CallbackContext context){
		Application.Quit();
	}
}
