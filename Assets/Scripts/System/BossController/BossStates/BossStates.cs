using UnityEngine;
using System.Collections;
using UnityEngine.AI;

public class BossIdleState : BaseState
{
    public BossIdleState(Animator animator) : base(animator)
    {
        
    }

    public override void onEnter()
    {
        animator.Play("Idle");
    }
}

public class BossChaseState : BaseState
{
    NavMeshAgent agent;
    BossController controller;
    public BossChaseState(BossController bossController, Animator animator, NavMeshAgent agent) : base(animator)
    {
        this.agent = agent;
        this.controller = bossController;
    }

    public override void onEnter()
    {
        // animator.Play("Chase");
        agent.enabled = true;
        agent.destination = controller.target.position;
    }

    public override void onExit()
    {
        agent.enabled = false;
    }
}

public class BossActionState : BaseState
{
    BossActionController actionController;
    BossController controller;
    BasicTimer windUpTimer;
    BasicTimer actionTimer;
    BossAction currentAction = null;
    bool performedAction = false;
    public BossActionState(BossController controller, Animator animator, BossActionController actionController) : base(animator)
    {
        this.actionController = actionController;
        this.controller = controller;

        windUpTimer = new BasicTimer();
        actionTimer = new BasicTimer();
    }

    public override void onEnter()
    {
        controller.activateRotator();
        windUpTimer.Reset();
        windUpTimer.activate();
        actionTimer.Reset();
        performedAction = false;
        currentAction = actionController.getActionFor(controller.getDistance());
        if(currentAction != null)
        {
            Debug.Log($"Attack selected {currentAction.data.actionName} with score {currentAction.calculateScore(controller.getDistance())}");
            animator.Play(currentAction.data.windUpName);
        }
        else
        {
            Debug.Log("No action selected");
        }

    }

    public override void update()
    {
        if (currentAction == null) return;

        if (!performedAction && windUpTimer.IsFinished(currentAction.data.windUpDuration))
        {
            performAction();
        }
        if (actionTimer.IsFinished(currentAction.data.actionDuration))
        {
            activateRecoveryTimer();
        }

        windUpTimer.Tick();
        actionTimer.Tick();
    }

    void performAction()
    {
        if (currentAction.data.attachable)
        {
            controller.updateRotator(currentAction.data.angularSpeed);
        }
        else
        {
            controller.deactivateRotator();
        }
        actionTimer.activate();
        performedAction = true;
        currentAction.performAction();
    }

    void activateRecoveryTimer()
    {
        controller.setRecoverTimer(currentAction.data.recoverDuration);
    }

    public override void onExit()
    {
        currentAction = null;
        controller.resetRotator();
    }
}

public class BossRecoverState : BaseState
{
    BossController controller;
    public BossRecoverState(BossController controller, Animator animator) : base(animator)
    {
        this.controller = controller;
    }

    public override void onEnter()
    {
        // animator.Play("Recover");
    }

    public override void update()
    {
        controller.recoverTimer -= Time.deltaTime;
    }

    public override void onExit()
    {
        controller.recoverTimer = 0;
    }
}

public class BossStaggerState : BaseState
{
    public BossStaggerState(Animator animator) : base(animator)
    {
        
    }
}

public class BossDeadState : BaseState
{
    BossController controller;
    public BossDeadState(BossController bossController, Animator animator) : base(animator)
    {
        this.controller = bossController;
    }

    public override void onEnter()
    {
        controller.die();
        animator.Play("Dying");
    }
}


public class BasicTimer
{
    private float elapsed;
    private bool isActivated = false;

    public bool IsFinished(float duration)
    {
        return elapsed >= duration;
    }

    public void activate()
    {
        isActivated = true;
    }

    public void deactivate()
    {
        isActivated = false;
    }

    public void Tick()
    {
        if(!isActivated) return;
        elapsed += Time.deltaTime;
    }

    public void Reset()
    {
        deactivate();
        elapsed = 0f;
    }
}