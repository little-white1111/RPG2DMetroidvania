using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//角色基类
public abstract class characterBase : MonoBehaviour
{
    #region 角色对象
    [Header("角色")]

    //角色对象
    public GameObject characterObject;

    // 角色刚体
    public Rigidbody2D characterRigidbody;

    // 角色动画
    public Animator characterAnimator;

    [SerializeField]
    // 角色墙体检测
    public Transform characterWallChecker;

    [SerializeField]
    // 角色地面检测
    public Transform characterGroundChecker;

    [SerializeField]
    // 角色输入处理对象
    public playerInputHandle characterInputHandle;
    #endregion

    #region 角色移动

    [Header("角色移动")]
    // 角色速度
    public Vector2 velocity = Vector2.zero;

    // 角色移动速度
    [SerializeField]
    public float moveSpeed { get; protected set; } = 10f;

    // 角色是否面向右
    public bool isFacingRight { get; protected set; } = true;

    // 角色转向方向
    public int faceDirection { get; protected set; } = 1;

    #endregion

    #region 角色跳跃
    // 角色最大跳跃次数
    public int MAX_JUMP_COUNT { get; protected set; } = 2;
    // 角色跳跃次数
    public int jumpCount { get; protected set; } = 0;
    // 角色跳跃速度
    [SerializeField]
    public float jumpSpeed { get; protected set; } = 20f;
    #endregion

    #region 角色冲刺
    // 角色冲刺速度
    [SerializeField]
    public float dashSpeed { get; protected set; } = 20f;

    // 角色冲刺持续时间
    [SerializeField]
    public float dashDuration { get; protected set; } = 1f;

    // 角色冲刺冷却时间
    [SerializeField]
    public float dashCooldown { get; protected set; } = 0.5f;

    
    #endregion

    #region 角色攻击
    // 角色攻击时间计数器
    public float attackTimer = 0f;

    // 角色攻击持续时间数组
    protected float[] attackDurations = new float[] { 0.5f, 1f, 1.5f };
    public float[] AttackDurations { get { return attackDurations; } }
    public void SetAttackDurations(float[] value) { attackDurations = value; }

    // 角色攻击切状态计时器
    public float attackSwitchStateTimer = 0f;

    // 角色攻击切状态持续时间
    protected float attackSwitchStateDuration = 0.6f;
    public float AttackSwitchStateDuration { get { return attackSwitchStateDuration; } }
    public void SetAttackSwitchStateDuration(float value) { attackSwitchStateDuration = value; }

    // 角色攻击连击（当前正在执行的攻击段数）
    [SerializeField]
    protected int attackCombo = 1;
    public int AttackCombo { get { return attackCombo; } }
    public void SetAttackCombo(int value) { attackCombo = value; }

    // 角色攻击连击最大值
    protected int MAX_ATTACK_COMBO = 3;
    public int MaxAttackCombo { get { return MAX_ATTACK_COMBO; } }
    public void SetMaxAttackCombo(int value) { MAX_ATTACK_COMBO = value; }

    // 角色攻击连击持续时间计数器
    public float attackComboDurationTimer = 0f;

    // 角色攻击连击持续时间
    protected float attackComboDuration = 1f;
    public float AttackComboDuration { get { return attackComboDuration; } }
    public void SetAttackComboDuration(float value) { attackComboDuration = value; }

    // 当前角色攻击段数（用于动画，在攻击开始时设置）
    public int currentAttackComboForAnimation = 1;

    #endregion

    #region 地面检测

    // 地面检测距离
    [SerializeField]
    public float groundCheckDistance { get; protected set; } = 1.81f;

    // 地面检测层
    [SerializeField]
    protected LayerMask groundLayer;

    // 角色是否在地面上
    public bool isGrounded = false;

    // 角色是否在移动
    public bool isMoving = false;

    // 角色垂直速度
    public float yVelocity = 0f;

    [SerializeField]
    public bool isGroundedDetect() => Physics2D.Raycast(characterGroundChecker.position, Vector2.down, groundCheckDistance, groundLayer);

    #endregion

    #region 初始化
    // Awake is called when the script instance is being loaded
    protected virtual void Awake()
    {
        // 如果 Inspector 中没有赋值，则自动获取组件
        if (!IsCharacterValid())
        {
            InitializeCharacter();
        }
        if (!IsCharacterRigidbodyValid())
        {
            InitializeCharacterRigidbody();
        }
        if (!IsCharacterAnimatorValid())
        {
            InitializeCharacterAnimator();
        }
    }

    // 初始化角色
    protected virtual void InitializeCharacter()
    {
        characterObject = gameObject;
        characterInputHandle = GetComponentInChildren<playerInputHandle>();
    }

    // 初始化角色刚体
    protected virtual void InitializeCharacterRigidbody()
    {
        if (characterObject == null)
        {
            InitializeCharacter();
        }
        if (characterObject != null)
        {
            characterRigidbody = characterObject.GetComponent<Rigidbody2D>();
        }
    }

    // 初始化角色动画
    protected virtual void InitializeCharacterAnimator()
    {
        if (characterObject == null)
        {
            InitializeCharacter();
        }
        if (characterObject != null)
        {
            characterAnimator = characterObject.GetComponentInChildren<Animator>();
        }
    }
    #endregion

    #region 通用方法
    // 检查角色对象是否存在
    protected virtual bool IsCharacterValid()
    {
        return characterObject != null;
    }

    // 检查角色刚体是否存在
    protected virtual bool IsCharacterRigidbodyValid()
    {
        return characterRigidbody != null;
    }

    // 检查角色动画是否存在
    protected virtual bool IsCharacterAnimatorValid()
    {
        return characterAnimator != null;
    }

    // 更新计时器（通用方法）
    public void UpdateTimer(ref float timer)
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
        else
        {
            timer = 0;
        }
    }

    //改变速度
    public virtual void ChangeVelocity(float x, float y)
    {
        Vector2 velocity = new Vector2(x, y);
        this.velocity = velocity;
        characterRigidbody.velocity = this.velocity;
    }
    #endregion

    #region 地面检测
    protected virtual void OnDrawGizmos()
    {
        if (groundCheckDistance <= 0)
        {
            return;
        }
        Gizmos.color = Color.red;
        Vector3 startPos = characterGroundChecker.position;
        Vector3 endPos = new Vector3(startPos.x, startPos.y - groundCheckDistance, startPos.z);
        Gizmos.DrawLine(startPos, endPos);
    }

    #endregion

    #region 角色控制器
    // 角色控制器（注意：移动、冲刺、跳跃、攻击逻辑已封装到状态机中）
    protected virtual void CharacterControllers()
    {
        // 攻击逻辑已封装到 AttackState 中，由状态机管理
        CharacterHorizontalMovementControllers();
        CharacterFlipControllers();
    }
    #endregion

    #region 角色移动
    protected virtual void CharacterHorizontalMovementControllers()
    {
        float xInput = characterInputHandle != null ? characterInputHandle.xInput : 0f;

        // 如果角色不存在，则不移动
        if (characterObject == null)
        {
            return;
        }
        // 如果角色刚体不存在，则不移动
        if (characterRigidbody == null)
        {
            return;
        }
        // 如果角色正在攻击，则不移动
        if (attackSwitchStateTimer > 0)
        {
            ChangeVelocity(0, characterRigidbody.velocity.y);
            return;
        }
        // 如果角色正在冲刺，则不移动
        if (dashTimer > 0)
        {
            // 冲刺时保持当前方向的速度
            float dashDirection = xInput != 0 ? Mathf.Sign(xInput) : (isFacingRight ? 1f : -1f);
            ChangeVelocity(dashDirection * dashSpeed, 0);
            return;
        }
        Vector2 currentVelocity = characterRigidbody.velocity;
        ChangeVelocity(xInput * moveSpeed, currentVelocity.y);
        isMoving = xInput != 0;
    }

    // 角色转向控制器
    protected virtual void CharacterFlipControllers()
    {
        float xInput = characterInputHandle != null ? characterInputHandle.xInput : 0f;
        if ((isFacingRight && xInput < 0) || (!isFacingRight && xInput > 0))
        {
            FlipCharacter();
        }
    }

    // 角色转向
    protected virtual void FlipCharacter()
    {
        // 角色是否面向右
        isFacingRight = !isFacingRight;
        // 角色转向方向
        faceDirection *= -1;
        // 角色转向（始终旋转180度）
        transform.Rotate(0, 180, 0);
    }
    protected virtual float GetCharacterHorizontalInput()
    {
        //默认不移动
        return 0f;
    }
    #endregion

    #region 角色跳跃
    // 注意：跳跃相关方法已封装到 JumpState 中
    #endregion

    #region 角色攻击
    // 角色攻击控制器
    protected virtual void CharacterAttackControllers()
    {
        // 更新攻击计时器
        UpdateTimer(ref attackTimer);

        // 更新攻击切状态计时器
        UpdateTimer(ref attackSwitchStateTimer);

        // 更新攻击连击持续时间计数器
        UpdateTimer(ref attackComboDurationTimer);

        // 如果攻击连击持续时间归零，重置连击数
        if (attackComboDurationTimer <= 0)
        {
            attackCombo = 1;
        }

        // 如果角色达到攻击条件，则攻击
        if (characterInputHandle.isAttack)
        {
            Attack();
        }
    }

    // 角色攻击
    protected virtual void Attack()
    {
        // 保存当前攻击段数（用于设置动画参数）
        currentAttackComboForAnimation = attackCombo;

        // 更新攻击连击持续时间计数器
        attackComboDurationTimer = attackComboDuration;

        // 更新攻击切状态计时器
        attackSwitchStateTimer = attackSwitchStateDuration;

        // 根据当前攻击段数设置攻击持续时间（使用数组索引，索引从0开始，攻击段数从1开始）
        int index = currentAttackComboForAnimation - 1;
        if (index >= 0 && index < attackDurations.Length)
        {
            attackTimer = attackDurations[index];
        }

        // 更新连击数
        if (attackCombo >= MAX_ATTACK_COMBO)
        {
            attackCombo = 1;
        }
        else
        {
            attackCombo++;
        }
    }
    #endregion

    #region Unity编辑器
    // 添加 OnValidate() 方法（放在类中任意位置，例如 Update() 后），用于自动更新jumpspeed而不受序列化持久值影响
#if UNITY_EDITOR
    protected virtual void OnValidate()
    {
        jumpSpeed = 20f;
        moveSpeed = 10f;
    }
#endif
    #endregion
}

//碰撞体检测基类
public abstract class collisionCheckerBase : MonoBehaviour
{
    [Header("碰撞体检测")]
    // 碰撞体检测对象
    protected GameObject collisionCheckerObject;
    // 碰撞体检测对象刚体
    protected Rigidbody2D collisionCheckerRigidbody;
    // 碰撞体检测对象动画
    protected Animator collisionCheckerAnimator;
    // 碰撞体检测对象碰撞体
    protected Collider2D collisionCheckerCollider;
    // 碰撞体检测对象碰撞体层
    [SerializeField]
    protected LayerMask collisionCheckerLayer;
    // 碰撞体检测距离(x轴)
    [SerializeField]
    protected float collisionCheckDistanceX = 0f;
    // 碰撞体检测距离(y轴)
    [SerializeField]
    protected float collisionCheckDistanceY = 0f;

    #region 初始化

    // Awake is called when the script instance is being loaded
    protected virtual void Awake()
    {
        if (!IsCollisionCheckerValid())
        {
            InitializeCollisionChecker();
        }
    }

    // 初始化碰撞体检测
    protected virtual void InitializeCollisionChecker()
    {
        collisionCheckerObject = gameObject;
    }
    #endregion

    #region 通用方法
    // 检查碰撞体检测是否存在
    protected virtual bool IsCollisionCheckerValid()
    {
        return collisionCheckerObject != null;
    }
    #endregion

    #region 碰撞体检测
    // 碰撞体检测
    protected virtual void CollisionCheckerControllers()
    {
        if (!IsCollisionCheckerValid())
        {
            return;
        }
        // 碰撞体检测
        collisionChecker();
    }

    //绘制碰撞体检测线
    protected virtual void OnDrawGizmos()
    {
        // 碰撞体检测线
        Gizmos.color = Color.red;
        Vector3 startPos = transform.position;
        Vector3 endPos = new Vector3(startPos.x + collisionCheckDistanceX, startPos.y + collisionCheckDistanceY, startPos.z);
        Gizmos.DrawLine(startPos, endPos);
    }

    // 碰撞体检测
    protected virtual void collisionChecker() { return; }

    //获取是否碰撞状态
    public virtual bool GetCollisionStatus()
    {
        return false;
    }

    //获取碰撞体检测距离
    public virtual float GetCollisionCheckDistanceX()
    {
        return 0f;
    }
    public virtual float GetCollisionCheckDistanceY()
    {
        return 0f;
    }

    #endregion
}

//状态机基类
public abstract class State
{
    #region 状态属性
    // 状态机当前状态
    protected State currentState = null;

    //状态机开始时间
    protected float startTime;

    //状态机结束时间
    protected float endTime;

    //状态机持续时间
    protected float duration;

    //状态机持续时间计数器
    protected float Timer;

    //状态机绑定角色
    protected Player player;

    //状态机绑定角色状态机
    protected playerStateMachine playerStateMachine = null;

    //状态动画参数名称
    protected string animParamName = "";
    #endregion

    #region 状态方法
    //构造函数
    public State(Player player, playerStateMachine playerStateMachine, string animParamName)
    {
        this.player = player;
        this.playerStateMachine = playerStateMachine;
        this.animParamName = animParamName;
    }

    //检测相关信息(碰撞检测,动画检测,输入检测,时间检测等)
    protected virtual void Check()
    {
        return;
    }

    #endregion

    #region 状态生命周期
    // 状态机生命周期
    public virtual void Enter()
    {
        startTime = Time.time;
        player.characterAnimator.SetBool(animParamName, true);
        Check();
    }

    //更新状态(每帧调用)
    public virtual void Update()
    {
        Check();
    }

    public virtual void Exit()
    {
        player.characterAnimator.SetBool(animParamName, false);
        return;
    }
    #endregion
}

