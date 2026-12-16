using UnityEngine;

public class StopSignController : MonoBehaviour
{

    #region Variables

    // SerializeFields
    [SerializeField] private float movementRange = 15f;
    [SerializeField] private float speed = 3;
    [SerializeField] private int direction = 1;

    // Private vars
    private Vector3 currentPos;
    private Vector3 currentTargetPos;

    #endregion

    #region Unity functions

    private void Awake()
    {
        Initialize();
    }

    private void Update()
    {
        MoveTowardsTarget();
        
        currentPos = transform.position;
        
        if (currentPos == currentTargetPos)
        {
            // Range times two is the length of the entire path. basically tells the sign to go the path's distance to the other direction.
            // So the 2 is not a magic number!!
            direction *= -1;
            currentTargetPos.x += movementRange * direction * 2;
        }
    }


    #endregion

    #region Functions

    // Initializes all the vars
    private void Initialize()
    {
        // If the direction is positive or negative decides which direction the sign moves first
        // If it is exactly 0, it won't move
        if (direction > 0)
        {
            direction = 1;
        }
        else if (direction < 0)
        {
            direction = -1;
        }
        
        currentPos = transform.position;
        
        // Sets target to be in the range and direction that was put in
        currentTargetPos = new Vector3(currentPos.x + movementRange * direction, currentPos.y, currentPos.z);
    }

    // Updates transform, called every frame. made a function for readability (line was too long)
    private void MoveTowardsTarget()
    {
        transform.position = Vector3.MoveTowards(currentPos, currentTargetPos, speed * Time.deltaTime);
    }

    #endregion

}
