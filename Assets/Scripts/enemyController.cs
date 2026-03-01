using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy: characterBase
{
   private enemyConfig enemyConfig = new enemyConfig();

   #region Unity生命周期方法
   void Start()
   {
   }
   void Update()
   {
   }
   #endregion

#region 初始化
    protected override void InitializeCharacter()
    {
        characterObject = GameObject.Find("enemy");
        if (!IsCharacterValid()) return;
        if (enemyConfig == null) return;
        // 初始化角色最大跳跃次数
        MAX_JUMP_COUNT = enemyConfig.DEFAULT_ENEMY_MAX_JUMP_COUNT;
        // 初始化角色冲刺速度
        dashSpeed = enemyConfig.DEFAULT_ENEMY_DASH_SPEED;
        // 初始化角色冲刺持续时间
        dashDuration = enemyConfig.DEFAULT_ENEMY_DASH_DURATION;
        // 初始化角色冲刺冷却时间
        dashCooldown = enemyConfig.DEFAULT_ENEMY_DASH_COOLDOWN;
        // 初始化角色攻击持续时间数组
        attackDurations = enemyConfig.DEFAULT_ENEMY_ATTACK_DURATIONS;
        // 初始化角色最大连击次数
        MAX_ATTACK_COMBO = enemyConfig.DEFAULT_ENEMY_MAX_ATTACK_COMBO;
        // 初始化角色攻击连击持续时间
        attackComboDuration = enemyConfig.DEFAULT_ENEMY_ATTACK_COMBO_DURATION;
        // 初始化角色攻击切状态持续时间
        attackSwitchStateDuration = enemyConfig.DEFAULT_ENEMY_ATTACK_SWITCH_STATE_DURATION;
    }
#endregion

#region 敌人移动
protected override float GetCharacterHorizontalInput()
{
    return 0f;
}
#endregion

}

public class enemyConfig
{
    public const float DEFAULT_ENEMY_MOVE_SPEED = 5f;
    public const float DEFAULT_ENEMY_JUMP_SPEED = 20f;
    public const int DEFAULT_ENEMY_MAX_JUMP_COUNT = 1;
    public const float DEFAULT_ENEMY_DASH_SPEED = 20f;
    public const float DEFAULT_ENEMY_DASH_DURATION = 0.5f;
    public const float DEFAULT_ENEMY_DASH_COOLDOWN = 1f;
    public const float DEFAULT_ENEMY_ATTACK_RANGE = 1f;
    public const float DEFAULT_ENEMY_ATTACK_DAMAGE = 10f;
    public const float DEFAULT_ENEMY_ATTACK_COOLDOWN = 1f;
    public const float DEFAULT_ENEMY_ATTACK_COMBO_DURATION = 1f;
    public static readonly float[] DEFAULT_ENEMY_ATTACK_DURATIONS = { 0.5f, 0.25f, 0.438f };
    public const float DEFAULT_ENEMY_ATTACK_SWITCH_STATE_DURATION = 0.6f;
    public const int DEFAULT_ENEMY_MAX_ATTACK_COMBO = 3;
}
