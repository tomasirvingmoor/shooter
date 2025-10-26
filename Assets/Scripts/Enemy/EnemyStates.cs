using UnityEngine;
using UnityEngine.Video;

public abstract class EnemyStates
{
    public abstract void Enter(EnemyBehavior context);
    public abstract void Execute(EnemyBehavior context);

    public abstract void Exit(EnemyBehavior context);
   
}

public class EnemyPatrolingStates : EnemyStates
{
    public override void Enter(EnemyBehavior context)
    {
        Debug.Log("Солдат патрулирует");
        context.SetWayPointPosition();
        context.EnemyAnimation.AnimateRun(true);
    }

    public override void Execute(EnemyBehavior context)
    {
        if (context.CanTouchWaypoint)
            context.SetWayPointPosition();

        if (context.EnemyCombat.CanSeePlayer)
            context.ChangeState(new EnemyPersecutionState());
        else
            context.EnemyMovement.MoveTo(context.Target().position);
    }

    public override void Exit(EnemyBehavior context)
    {
        context.EnemyAnimation.AnimateRun(false);
    }
}

public class EnemyPersecutionState : EnemyStates
{
    public override void Enter(EnemyBehavior context)
    {
        Debug.Log("Солдат преследует игрока");
        context.EnemyAnimation.AnimateRun(true);
    }

    public override void Execute(EnemyBehavior context)
    {
        if(context.EnemyCombat.CanSeePlayer)
        {
            context.EnemyCombat.SetPlayer();
            Debug.Log("Игрока видно");

            if (context.EnemyCombat.CanShoot)
                context.ChangeState(new EnemyShootingState());
            else
                context.EnemyMovement.MoveTo(context.Target().position);
        }
        else
        {
            context.ChangeState(new EnemyPatrolingStates());
        }

    }

    public override void Exit(EnemyBehavior context)
    {
        context.EnemyAnimation.AnimateRun(false);
    }
}

public class EnemyShootingState : EnemyStates
{
    public override void Enter(EnemyBehavior context)
    {
        Debug.Log("враг стреляет по игроку");
        context.EnemyAnimation.AnimateShoot(true);
    }

    public override void Execute(EnemyBehavior context)
    {       
        if (context.EnemyCombat.CanShoot)            
           context.EnemyCombat.Shoot();
        else
            context.ChangeState(new EnemyPersecutionState());
    }

    public override void Exit(EnemyBehavior context)
    {
        context.EnemyAnimation.AnimateShoot(false);
    }

    

}
