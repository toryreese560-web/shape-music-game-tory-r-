// using System.Collections;
// using System.Collections.Generic;
using UnityEngine;

public enum MovementType
{
    SineWave,
    Circle,
    FigureEight,
    Spiral,
}

[CreateAssetMenu (
    fileName = "NewMovementProfile",
    menuName = "Enemy Movememnt/Movement Profile"
)]

public class EnemyMovementProfile : ScriptableObject
{

    [Header("Movement Type")]
    public MovementType movementType ; 

    [Header("Movement Peramerters")]
    [Min(0f)]
    public float speed = 2f; 

    [Min(0f)]
    public float amplitude = 2f; 

    [Min(0f)]
    public float frequency = 1f;

    [Header("Movement Options")]
    public bool randomizeStartingPhase = false; 
    public bool reverseDirection = false; 

    // // Start is called before the first frame update
    // void Start()
    // {
        
    // }

    // // Update is called once per frame
    // void Update()
    // {
        
    // }
}
