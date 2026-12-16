using System;
using UnityEngine;
using UnityEngine.AI;

public class RacerController : MonoBehaviour
{

    #region Variables

    // SerializeFields
    [SerializeField] private RacerSettings settings;
    [SerializeField] private Transform finalDestination;

    // init in start or awake
    private NavMeshAgent agent;
    private float speed;
    private float stoppingDistance;
    
    // private
    private bool isReachedGoal = false;
    
    // Constants
    private const string SPECIAL_AREA_NAME = "Special";
    
    // events
    public event Action<string> OnGoalReached;
    
    #endregion

    #region Unity methods

    private void Awake()
    {
        // I know you hate getComponent Lior! but its a component that is always on the same gameobject as the script, and it happens just once and is being saved!
        agent = GetComponent<NavMeshAgent>();

        // Instead of errors, it just disables this if one of them is missing
        if (finalDestination == null || settings == null || agent == null)
        {
            enabled = false;
        }
    }

    private void Start()
    {
        Initialize();
    }

    private void Update()
    {
        // when the goal is reached, it calls the event
        if(ReachedGoal()) OnGoalReached?.Invoke(settings.RacerName);
    }

    #endregion

    #region Functions

    // initializes everything that needs to be
    private void Initialize()
    {
        // init racer speed
        speed = settings.GetSpeed();

        // sets agent speed
        agent.speed = speed;
        
        // Sets stopping distance - so i only read it once
        stoppingDistance = agent.stoppingDistance;

        // init the special area's cost (not scalable, it is specific to this area - might change later)
        InitSpecialAreaCost();
        
        //Sets the destination for the agent
        SetDestination(finalDestination.position);
    }
    
    
    
    // initializes the area cost of the special area
    private void InitSpecialAreaCost()
    {
        int areaIndex = NavMesh.GetAreaFromName(SPECIAL_AREA_NAME);
        if (areaIndex == -1) return;
        agent.SetAreaCost(areaIndex, settings.SpecialAreaCost);
    }
    
    // Sets the actual destination that the agent is currently navigating towards
    private void SetDestination(Vector3 dest)
    {
        agent.SetDestination(dest);
    }

    // Checks if the agent is in a close enough distance from the end goal
    private bool ReachedGoal()
    {
        float distance = Vector3.Distance(transform.position, finalDestination.position);
        if (!isReachedGoal && distance <= stoppingDistance)
        {
            isReachedGoal = true;
            return true;
        }
        return false;
    }
    
    #endregion

}
