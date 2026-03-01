using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : characterBase
{
    [Header("玩家配置")]
    // 玩家配置
    private playerConfig playerConfig = new playerConfig();

    //玩家状态机
    public playerStateMachine playerStateMachine = new playerStateMachine();

    #region Unity生命周期方法
    // Start is called before the first frame update
    void Start()
    {
        // 初始化角色对象（如果还没有初始化）
        if (IsCharacterValid())
        {
            InitializeCharacter();
            InitializeCharacterRigidbody();
            InitializeCharacterAnimator();
            characterInputHandle.Initialize();
            playerStateMachine.Initialize();
        }
    }
    // Update is called once per frame
    void Update()
    {
        // 调用基类 Update，确保 groundCheckController 先更新并同步状态
        characterInputHandle.Update();
        playerStateMachine.Update();
        // 角色控制器
        CharacterControllers();
    }

    #endregion

    #region 初始化

    // 初始化角色
    protected override void InitializeCharacter()
    {
        base.InitializeCharacter();
        characterObject = GameObject.Find("player");

        if (!IsCharacterValid()) return;

        if (playerConfig == null) return;

        // 初始化玩家输入处理对象
        if (characterInputHandle == null)
        {
            characterInputHandle = new playerInputHandle();
        }

        // 初始化角色最大跳跃次数
        MAX_JUMP_COUNT = playerConfig.DEFAULT_PLAYER_MAX_JUMP_COUNT;
        // 初始化角色冲刺速度
        dashSpeed = playerConfig.DEFAULT_PLAYER_DASH_SPEED;
        // 初始化角色冲刺持续时间
        dashDuration = playerConfig.DEFAULT_PLAYER_DASH_DURATION;
        // 初始化角色冲刺冷却时间
        dashCooldown = playerConfig.DEFAULT_PLAYER_DASH_COOLDOWN;
        // 初始化角色攻击持续时间数组
        attackDurations = playerConfig.DEFAULT_PLAYER_ATTACK_DURATIONS;
        // 初始化角色最大连击次数
        MAX_ATTACK_COMBO = playerConfig.DEFAULT_PLAYER_MAX_ATTACK_COMBO;
        // 初始化角色攻击连击持续时间
        attackComboDuration = playerConfig.DEFAULT_PLAYER_ATTACK_COMBO_DURATION;
        // 初始化角色攻击切状态持续时间
        attackSwitchStateDuration = playerConfig.DEFAULT_PLAYER_ATTACK_SWITCH_STATE_DURATION;
    }

    #endregion

    #region 角色移动

    // 获取角色水平输入
    protected override float GetCharacterHorizontalInput()
    {
        return characterInputHandle.xInput;
    }

    #endregion


    #region Unity编辑器
    // 添加 OnValidate() 方法（放在类中任意位置，例如 Update() 后），用于自动更新jumpspeed而不受序列化持久值影响
#if UNITY_EDITOR
    protected override void OnValidate()
    {
        if (playerConfig == null) return;
        jumpSpeed = playerConfig.DEFAULT_PLAYER_JUMP_SPEED;
        moveSpeed = playerConfig.DEFAULT_PLAYER_MOVE_SPEED;
        dashSpeed = playerConfig.DEFAULT_PLAYER_DASH_SPEED;
        dashDuration = playerConfig.DEFAULT_PLAYER_DASH_DURATION;
        dashCooldown = playerConfig.DEFAULT_PLAYER_DASH_COOLDOWN;
        attackDurations = playerConfig.DEFAULT_PLAYER_ATTACK_DURATIONS;
        attackComboDuration = playerConfig.DEFAULT_PLAYER_ATTACK_COMBO_DURATION;
        attackSwitchStateDuration = playerConfig.DEFAULT_PLAYER_ATTACK_SWITCH_STATE_DURATION;
        MAX_ATTACK_COMBO = playerConfig.DEFAULT_PLAYER_MAX_ATTACK_COMBO;
        MAX_JUMP_COUNT = playerConfig.DEFAULT_PLAYER_MAX_JUMP_COUNT;
    }
#endif
    #endregion

}

public class playerConfig
{
    // 玩家默认移动速度
    public const float DEFAULT_PLAYER_MOVE_SPEED = 10f;
    // 玩家默认跳跃速度
    public const float DEFAULT_PLAYER_JUMP_SPEED = 20f;
    // 玩家默认冲刺速度
    public const float DEFAULT_PLAYER_DASH_SPEED = 60f;
    // 玩家默认冲刺持续时间
    public const float DEFAULT_PLAYER_DASH_DURATION = 0.1f;
    // 玩家默认最大跳跃次数
    public const int DEFAULT_PLAYER_MAX_JUMP_COUNT = 2;
    // 玩家默认冲刺冷却时间
    public const float DEFAULT_PLAYER_DASH_COOLDOWN = 1f;
    // 玩家默认攻击持续时间
    public const float DEFAULT_PLAYER_ATTACK_DURATION = 0.5f;
    // 玩家默认攻击连击持续时间
    public const float DEFAULT_PLAYER_ATTACK_COMBO_DURATION = 1f;
    // 玩家默认攻击持续时间数组
    public static readonly float[] DEFAULT_PLAYER_ATTACK_DURATIONS = { 0.5f, 0.25f, 0.438f };
    // 玩家默认攻击切状态持续时间
    public const float DEFAULT_PLAYER_ATTACK_SWITCH_STATE_DURATION = 0.6f;
    // 玩家默认最大连击次数
    public const int DEFAULT_PLAYER_MAX_ATTACK_COMBO = 3;
}
