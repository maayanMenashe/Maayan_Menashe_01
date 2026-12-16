using UnityEngine;

[CreateAssetMenu(fileName = "RacerSettings", menuName = "Scriptable Objects/RacerSettings")]
public class RacerSettings : ScriptableObject
{
    #region SerializeFields

    // The base variables for this SO
    [SerializeField] private float baseSpeed = 10f;
    [SerializeField] private float speedMult = 1f;
    [SerializeField] private float specialAreaCost = 10f;
    [SerializeField] private string racerName = "Racer";

    #endregion

    #region Properties

    // This is specifically just public getters, since these fields need to be accessed through other scripts
    public string RacerName => racerName;
    public float SpecialAreaCost => specialAreaCost;

    #endregion

    #region Functions

    // Calculates the speed. this is the speed related fields dont need a public getter
    public float GetSpeed()
    {
        return baseSpeed * speedMult;
    }

    #endregion

}
