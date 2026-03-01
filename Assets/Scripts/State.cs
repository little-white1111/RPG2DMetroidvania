using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//闲置状态
public class IdleState : State
{
    #region 状态机属性
    #endregion

    #region 状态机方法
    //构造函数
    public IdleState(Player player, playerStateMachine playerStateMachine, string animParamName) : base(player, playerStateMachine, animParamName)
    {
        this.animParamName = animParamName;
        this.playerStateMachine = playerStateMachine;
        this.player = player;
    }

    //进入状态
    public override void Enter()
    {
        base.Enter();
        player.ChangeVelocity(0, 0);
    }

    //退出状态
    public override void Exit()
    {
        base.Exit();
    }

    //更新状态
    public override void Update()
    {
        base.Update();
        if (player.characterInputHandle.xInput != 0)
        {
            playerStateMachine.ChangeState(playerStateMachine.MoveState);
            return;
        }
        if (player.characterInputHandle.isAttack)
        {
            playerStateMachine.ChangeState(playerStateMachine.AttackState);
            return;
        }
        if (player.characterInputHandle.isDash)
        {
            playerStateMachine.ChangeState(playerStateMachine.DashState);
            return;
        }
        if (player.characterInputHandle.isJump)
        {
            playerStateMachine.ChangeState(playerStateMachine.JumpState);
            return;
        }
    }
    #endregion
}

//移动状态
public class MoveState : State
{

    #region 状态机属性
    private float moveSpeed = 0f;
    #endregion

    #region 状态机方法
    public MoveState(Player player, playerStateMachine playerStateMachine, string animParamName) : base(player, playerStateMachine, animParamName)
    {
        this.animParamName = animParamName;
        this.playerStateMachine = playerStateMachine;
        this.player = player;
        this.moveSpeed = player.moveSpeed;
    }

    //进入状态
    public override void Enter()
    {
        base.Enter();
        player.ChangeVelocity(player.characterInputHandle.xInput * moveSpeed, 0);
    }

    //更新状态
    public override void Update()
    {
        base.Update();

        // 状态转换检查
        if (player.characterInputHandle.xInput == 0)
        {
            playerStateMachine.ChangeState(playerStateMachine.IdleState);
            return;
        }
        if (player.characterInputHandle.isAttack)
        {
            playerStateMachine.ChangeState(playerStateMachine.AttackState);
            return;
        }
        if (player.characterInputHandle.isDash)
        {
            playerStateMachine.ChangeState(playerStateMachine.DashState);
            return;
        }
        if (player.characterInputHandle.isJump)
        {
            playerStateMachine.ChangeState(playerStateMachine.JumpState);
            return;
        }
    }

    //退出状态
    public override void Exit()
    {
        base.Exit();
    }
}

//攻击状态
public class AttackState : State
{
    public AttackState(Player player, playerStateMachine playerStateMachine, string animParamName) : base(player, playerStateMachine, animParamName)
    {
        this.animParamName = animParamName;
        this.playerStateMachine = playerStateMachine;
        this.player = player;
    }

    //进入状态
    public override void Enter()
    {
        base.Enter();
    }

    //更新状态
    public override void Update()
    {
        base.Update();
        // 执行攻击控制
        CharacterAttackControllers();

        // 状态转换检查
        // 如果攻击切状态计时器归零，可以转换到其他状态
        if (player.attackSwitchStateTimer <= 0)
        {
            if (player.characterInputHandle.xInput != 0 && player.isGrounded)
            {
                playerStateMachine.ChangeState(playerStateMachine.MoveState);
                return;
            }
            if (player.isGrounded && player.characterInputHandle.xInput == 0)
            {
                playerStateMachine.ChangeState(playerStateMachine.IdleState);
                return;
            }
            if (!player.isGrounded)
            {
                playerStateMachine.ChangeState(playerStateMachine.JumpState);
                return;
            }
        }
    }

    //退出状态
    public override void Exit()
    {
        base.Exit();
    }

    #region 攻击逻辑方法
    // 角色攻击控制器
    protected virtual void CharacterAttackControllers()
    {
        // 更新攻击计时器
        player.UpdateTimer(ref player.attackTimer);

        // 更新攻击切状态计时器
        player.UpdateTimer(ref player.attackSwitchStateTimer);

        // 更新攻击连击持续时间计数器
        player.UpdateTimer(ref player.attackComboDurationTimer);

        // 如果攻击连击持续时间归零，重置连击数
        if (player.attackComboDurationTimer <= 0)
        {
            player.SetAttackCombo(1);
        }

        // 如果角色达到攻击条件，则攻击（在攻击状态下，允许连击）
        if (CharacterAttackable())
        {
            Attack();
        }
    }

    // 判断角色是否攻击
    protected bool CharacterAttackable()
    {
        return player.attackTimer <= 0 && player.characterInputHandle != null && player.characterInputHandle.isAttack;
    }

    // 角色攻击
    protected void Attack()
    {
        // 保存当前攻击段数（用于设置动画参数）
        player.currentAttackComboForAnimation = player.AttackCombo;

        // 更新攻击连击持续时间计数器
        player.attackComboDurationTimer = player.attackComboDuration;

        // 更新攻击切状态计时器
        player.attackSwitchStateTimer = player.attackSwitchStateDuration;

        // 根据当前攻击段数设置攻击持续时间（使用数组索引，索引从0开始，攻击段数从1开始）
        int index = player.currentAttackComboForAnimation - 1;
        if (index >= 0 && index < player.attackDurations.Length)
        {
            player.attackTimer = player.attackDurations[index];
        }

        // 更新连击数
        if (player.attackCombo >= player.MAX_ATTACK_COMBO)
        {
            player.SetAttackCombo(1);
        }
        else
        {
            player.SetAttackCombo(player.attackCombo + 1);
        }
    }

    #endregion
}

//冲刺状态
public class DashState : State
{
    #region 状态机属性

    // 角色冲刺速度
    private float dashSpeed = 0f;
    // 角色冲刺持续时间
    private float dashDuration = 0f;
    // 角色冲刺冷却时间
    private float dashCooldown = 0f;
    // 角色冲刺计数器
    private float dashTimer = 0f;
    // 角色冲刺冷却计数器
    private float dashCooldownTimer = 0f;

    #endregion

    #region 状态机方法
    public DashState(Player player, playerStateMachine playerStateMachine, string animParamName) : base(player, playerStateMachine, animParamName)
    {
        this.animParamName = animParamName;
        this.playerStateMachine = playerStateMachine;
        this.player = player;
        this.dashSpeed = player.dashSpeed;
        this.dashDuration = player.dashDuration;
        this.dashCooldown = player.dashCooldown;
    }

    //进入状态
    public override void Enter()
    {
        base.Enter();
        player.characterAnimator.SetBool(animParamName, true);
        // 执行冲刺
        Dash();
    }

    //更新状态
    public override void Update()
    {
        base.Update();
        // 执行冲刺控制
        CharacterDashControllers();

        // 状态转换检查
        if (player.dashTimer <= 0)
        {
            if (player.characterInputHandle.xInput != 0 && player.isGroundedDetect())
            {
                playerStateMachine.ChangeState(playerStateMachine.MoveState);
            }
            else if (player.characterInputHandle.xInput == 0 && player.isGroundedDetect())
            {
                playerStateMachine.ChangeState(playerStateMachine.IdleState);
            }
            else if (!player.isGroundedDetect())
            {
                playerStateMachine.ChangeState(playerStateMachine.JumpState);
            }
            return;
        }
    }

    //退出状态
    public override void Exit()
    {
        base.Exit();
    }

    #endregion

    #region 冲刺逻辑方法
    // 角色冲刺控制器
    protected virtual void CharacterDashControllers()
    {
        if (player.characterObject == null)
        {
            return;
        }

        // 更新冷却计时器
        player.UpdateTimer(ref dashCooldownTimer);

        // 更新冲刺计时器
        player.UpdateTimer(ref dashTimer);

        // 冲刺时保持当前方向的速度
        float xInput = player.characterInputHandle != null ? player.characterInputHandle.xInput : 0f;
        float dashDirection = xInput != 0 ? Mathf.Sign(xInput) : (player.isFacingRight ? 1f : -1f);
        player.ChangeVelocity(dashDirection * dashSpeed, 0);
    }

    // 角色冲刺
    protected virtual void Dash()
    {
        dashTimer = dashDuration;
        dashCooldownTimer = dashCooldown;
    }
    #endregion
}

//跳跃状态
public class JumpState : State
{

    #region 状态机属性
    // 角色跳跃速度
    private float jumpSpeed = 0f;
    // 角色最大跳跃次数
    private int MAX_JUMP_COUNT = 0;
    // 角色跳跃次数
    private int jumpCount = 0;

    // 角色是否跳跃
    private bool isJump = false;
    #endregion

    public JumpState(Player player, playerStateMachine playerStateMachine, string animParamName) : base(player, playerStateMachine, animParamName)
    {
        this.animParamName = animParamName;
        this.playerStateMachine = playerStateMachine;
        this.player = player;
        this.jumpSpeed = player.jumpSpeed;
        this.MAX_JUMP_COUNT = player.MAX_JUMP_COUNT;
        this.jumpCount = player.jumpCount;
    }

    //进入状态
    public override void Enter()
    {
        base.Enter();
    }

    //更新状态
    public override void Update()
    {
        base.Update();
        // 执行跳跃控制
        CharacterJumpControllers();

        // 状态转换检查
        if (player.isGrounded && player.characterRigidbody != null && player.characterRigidbody.velocity.y <= 0.1f)
        {
            if (player.characterInputHandle.xInput != 0)
            {
                playerStateMachine.ChangeState(playerStateMachine.MoveState);
            }
            else
            {
                playerStateMachine.ChangeState(playerStateMachine.IdleState);
            }
            return;
        }
    }

    //退出状态
    public override void Exit()
    {
        base.Exit();
    }

    #region 跳跃逻辑方法
    // 角色跳跃控制器
    protected virtual void CharacterJumpControllers()
    {
        if (player.characterObject == null || player.characterRigidbody == null)
        {
            return;
        }

        // 如果角色在地面上且垂直速度向下或为零，则跳跃次数归零
        // 这样可以避免在跳跃瞬间被误判为在地面上
        if (player.isGrounded && player.characterRigidbody.velocity.y <= 0.1f)
        {
            player.jumpCount = 0;
        }

        // 如果角色能跳跃，则跳跃
        if (CharacterJumpable() && jumpCount < MAX_JUMP_COUNT)
        {
            Jump();
        }
    }


    // 判断角色是否跳跃
    protected virtual bool CharacterJumpable()
    {
        return player.characterInputHandle != null && player.characterInputHandle.isJump;
    }

    // 角色跳跃
    protected virtual void Jump()
    {
        if (player.characterObject == null || player.characterRigidbody == null)
        {
            return;
        }

        Vector2 currentVelocity = player.characterRigidbody.velocity;
        player.ChangeVelocity(currentVelocity.x, jumpSpeed);
        jumpCount++;
    }
    #endregion
}
