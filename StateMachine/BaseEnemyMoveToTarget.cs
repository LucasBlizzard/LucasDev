using UnityEngine;

public abstract class BaseEnemyMoveToTarget : NewBaseState<EnemyCharacter>
{
    protected EnemyCharacter enemyChar;
    public override void Enter(EnemyCharacter character)
    {
        enemyChar = character;

        enemyChar.Path.simulateMovement = true;
        enemyChar.FindBestTarget();

        SubscribeEvents();

        if(enemyChar.animatorController)
        enemyChar.animatorController.SwitchAnimation(AnimationsToSwtichTo.Move);
    }
    public override void Exit()
    {
        CleanupEvents();
    }


    
    protected void CheckPathToTarget()
    {
        var ai = enemyChar.Path;

        // Path still calculating
        if (ai.pathPending) return;

        // Only real unreachable case
        if (!ai.hasPath)
        {
            Debug.Log("Target unreachable → fallback to wall");
            PathError();
        }
    }


    protected void FaceDirectionMoving()
    {
        float x = enemyChar.Path.desiredVelocity.x;

        if (Mathf.Abs(x) < 0.1f) return;

        float flip = x > 0 ? 1f : -1f;
        var scale = new Vector3(flip, 1, 1);

        enemyChar.GetEnemyCharGO().transform.localScale = scale;
        enemyChar.healthBar.transform.localScale = scale;
    }

    protected void PathError()
    {
       // Debug.Log("No valid path!");

        if (TowerManager.Instance.AllWallTowersAlives.Count == 0) return;

        enemyChar.StartCoroutine(enemyChar.FindTargetByPath(
            TowerManager.Instance.AllWallTowersAlives,
            closestWall =>
            {
                if (closestWall != null)
                {
                    var holder = closestWall as TowerHolder;
                    enemyChar.SetTarget(holder.CurrentTower);
                }
            }
        ));
    }

    protected   void SubscribeEvents()
    {
        TowerManager.Instance.OnBuildingPlaced += NewTowerBeenPlaced;
        enemyChar.OnEnemiesInRangeChanged += EnemiesInRangedChanged;
        enemyChar.OnDeathNew += EnemyDied;
    }

    protected void CleanupEvents()
    {
        TowerManager.Instance.OnBuildingPlaced -= NewTowerBeenPlaced;
        enemyChar.OnEnemiesInRangeChanged -= EnemiesInRangedChanged;
        enemyChar.OnDeathNew -= EnemyDied;
    }

    private void EnemyDied(IDamageable _)
    {
        CleanupEvents();
    }

    
    protected virtual void EnemiesInRangedChanged()
    {
        // if(enemyChar.targetDamageable is Wall) return;

        // ------------------------------------
        // SAFE POSITION PICKER (ONE-LINER FIX)
        // ------------------------------------
        KnightCharacter closestKnight = FindClosestUtility.FindClosestLinear(
            enemyChar.GetEnemyCharGO().transform.position,
            enemyChar.enemiesInRange,
            k => k ? k.transform.position : enemyChar.transform.position // avoids crashes
        );

        if (closestKnight)
            enemyChar.SetTarget(closestKnight);
    }

    protected virtual void NewTowerBeenPlaced()
    {
        enemyChar.FindBestTarget();
    }
}

