using DG.Tweening;
using UnityEngine;

public class BossDeadState : BossBaseState
{
    public BossDeadState(BossStateMachine b) : base(b) { }
    
    public override void Enter()
    {
        boss.animator.Play(boss.idleAnim);
        boss.transform.DOMove(boss.deadGoToPos.position, boss.deadLeaveSpeed);
    }

    public override void Update()
    {

    }

    public override void Exit()
    {

    }
}
