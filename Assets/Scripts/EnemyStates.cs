using UnityEngine;
using UnityEngine.Video;

public abstract class EnemyStates
{
    public abstract void Enter(EnemyBeheavior context);
    public abstract void Execute(EnemyBeheavior context);

    public abstract void Exit(EnemyBeheavior context);
   
}

public class EnemyPatrolingStates : EnemyStates
{
    public override void Enter(EnemyBeheavior context)
    {
        Debug.Log("Солдат патрулирует");
        context.SetWPPos();
    }

    public override void Execute(EnemyBeheavior context)
    {
        if (context.CanTouchWaypoint)
            context.SetWPPos();

        if (context.HavePlayer)
            context.ChangeState(new EnemyPersecutionState());
        else
            context.Moving();
    }

    public override void Exit(EnemyBeheavior context)
    {
        context.AnimateRun(false);
    }
}

public class EnemyPersecutionState : EnemyStates
{
    public override void Enter(EnemyBeheavior context)
    {
        Debug.Log("Солдат преследует игрока");
    }

    public override void Execute(EnemyBeheavior context)
    {
        if(context.HavePlayer)
        {
            context.SetTarget();
            Debug.Log("Игрока видно");

            if (context.CanSoot)
                context.ChangeState(new EnemyShootingState());
            else
                context.Moving();
        }
        else
        {
            context.ChangeState(new EnemyPatrolingStates());
        }

    }

    public override void Exit(EnemyBeheavior context)
    {
        context.AnimateRun(false);
    }
}

public class EnemyShootingState : EnemyStates
{
    public override void Enter(EnemyBeheavior context)
    {
        Debug.Log("враг стреляет по игроку");
    }

    public override void Execute(EnemyBeheavior context)
    {
        context.AnimateShoot(true);
        if (context.HavePlayer)
        {
            context.SetTarget();
            if (context.CanSoot)
                context.Shoot();
            else
                context.ChangeState(new EnemyPersecutionState());
        }
        else
            context.ChangeState(new EnemyPersecutionState());
        
    }

    public override void Exit(EnemyBeheavior context)
    {
        context.AnimateShoot(false);
        
    }
}
