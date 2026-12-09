using UnityEngine;
using UnityEngine.InputSystem;

public class SelectTarget : MonoBehaviour
{
    Input _input;
    private void Awake()
    {
        _input = new Input();

    }
    private void OnEnable()
    {
        _input.Enable();
    }
    private void OnDisable()
    {
        _input.Distance();
    }
    private void Start()
    {
        _input.Unit.Select.performed += _ => SelectUnit();  
    }
    private void SelectUnit()
    {
        if(_gameManager.playerTurn)
        {
            Vector2 mousePos = _input.Agent.MousePosition.ReadValue<Vector2>(); // Get the mouse position in screen coordinates
            Ray clickRay = Camera.main.ScreenPointToRay(mousePos); // Create a ray from the camera to the mouse position
            RaycastHit hitInfo;
            
            if(Physics.Raycast(clickRay, out hitInfor))
            {
                Gameobject target = hitInfo.transform.gameObject; // Get the game object that was hit by the raycast
                float distance = Vector3.Distance(target.transform.position,
                SelectedActor.transform.position); // Calculate the distance between the selected actor and the target

                if(_selectedFeat !=null && _selectedFeat.Range > distance)
                {
                    _gameManager.LogFeat(_selectedFeat,target); // Log the feat if the target is within range
                    return;
                }
                else if (_selectedFeat != null && _selectedFeat.Range < distance)
                {
                    _uiManager.LogMessage("Target is out of range"); // Log a message if the target is out of range
                    return;
                }
                else if(_selectedFeat == null)
                {
                   float x = Mathf.RoundToInt(hitInfo.point.x); // Round the y-coordinate of the hit point to the nearest integer
                   float y = Mathf.RoundToInt(hitInfo.point.y); // Round the y-coordinate of the hit point to the nearest integer
                float z = Mathf.RoundToInt(hitInfo.point.z); // Round the z-coordinate of the hit point to the nearest integer
                   Vector3 destination = new Vector3(x,y,z); // Create a new vector with the rounded coordinates
                    _gameManager.LogFeat(destination); 
                }
            }
        }
     selectedFeat = null; 
    }
}
