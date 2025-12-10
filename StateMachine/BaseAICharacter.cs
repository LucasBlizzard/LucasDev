using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;
using UnityEngine.Serialization;


[RequireComponent(typeof(AIPath))]
[RequireComponent(typeof(AIDestinationSetter))]
[RequireComponent(typeof(Seeker))]
public abstract class BaseAICharacter : BaseCharacter
{


    [field: Header("Pathfinding Refrences")]
    public AIPath Path { get; private set; }
    public Seeker Seeker { get; private set; }
    public AIDestinationSetter DestinationSetter { get; private set; }
    
    [Header("Attacking Detection")]
    public AIAttackRangeDetector AttackRangeDetector;
    public List<IDamageable> targetsInAttackRange = new();

    public override void InitializeCharacter()
    {
        base.InitializeCharacter();

        AttackRangeDetector = GetComponentInChildren<AIAttackRangeDetector>();
        AttackRangeDetector.IntializeTowerHolderDetector(this);

        Path = GetComponent<AIPath>();
        Seeker = GetComponent<Seeker>();
        DestinationSetter = GetComponent<AIDestinationSetter>();

        var attackerData = data as BaseAIAttackerData;
        Path.maxSpeed = attackerData.MoveSpeed;
    }

    public void DamageableEnteredAttackRange(IDamageable other)
    {
         if (targetsInAttackRange.Contains(other)) return;

        targetsInAttackRange.Add(other);
        other.OnDeathNew += RemoveDamageableFromAttackRangeList;
    
    }
    public void DamageableLeftAttackRange(IDamageable other)
    {
        if (!targetsInAttackRange.Contains(other)) return;

        targetsInAttackRange.Remove(other);
        other.OnDeathNew -= RemoveDamageableFromAttackRangeList;
    }
    public void RemoveDamageableFromAttackRangeList(IDamageable other)
    {
        other.OnDeathNew -= RemoveDamageableFromAttackRangeList;
        targetsInAttackRange.Remove(other);
    }
    
    


  
}
