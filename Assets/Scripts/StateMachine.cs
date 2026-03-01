using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//角色状态管理类
public class playerStateMachine
{
  #region 状态机属性
  //玩家当前状态
  public State currentState { get; private set; } = null;

  //绑定玩家
  protected Player player;

  //状态机状态
  public State IdleState { get; private set; } = null;
  public State MoveState { get; private set; } = null;
  public State AttackState { get; private set; } = null;
  public State DashState { get; private set; } = null;
  public State JumpState { get; private set; } = null;
  #endregion

  #region 初始化
  // Awake is called when the script instance is being loaded
  public void Initialize()
  {
    GameObject playerObject = GameObject.Find("player");
    if (playerObject == null)
    {
      Debug.LogError("找不到名为 'player' 的游戏对象！");
      return;
    }

    player = playerObject.GetComponent<Player>();
    if (player == null)
    {
      Debug.LogError("'player' 游戏对象上找不到 Player 组件！");
      return;
    }

    if (player.characterInputHandle == null)
    {
      Debug.LogError("Player 组件的 characterInputHandle 未初始化！");
      return;
    }

    IdleState = new IdleState(player, this, "idle");
    MoveState = new MoveState(player, this, "move");
    AttackState = new AttackState(player, this, "attack");
    DashState = new DashState(player, this, "dash");
    JumpState = new JumpState(player, this, "jump");
    this.ChangeState(IdleState);
  }

  public void Update()
  {
    currentState?.Update();
  }

  #endregion

  #region 状态机方法

  //改变状态
  public void ChangeState(State state)
  {
    currentState?.Exit();
    currentState = state;
    currentState?.Enter();
  }
  #endregion
}