using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class groundCheckController : collisionCheckerBase
{
    [Header("地面检测配置")]
    private groundCheckConfig groundCheckConfig = new groundCheckConfig();
    // 地面检测距离
    [SerializeField]
    private float groundCheckDistance = groundCheckConfig.DEFAULT_GROUND_CHECK_DISTANCE;
    // 地面检测层
    [SerializeField]
    private LayerMask groundLayer;
    // 是否在地面上（使用属性以便外部直接访问）
    [SerializeField]
    private bool _isGrounded = false;
    
    // 公共属性，允许外部直接访问和设置
    public bool isGrounded
    {
        get { return _isGrounded; }
        set { _isGrounded = value; }
    }

    #region Unity生命周期方法
    // Start is called before the first frame update
    void Start()
    {

    }
    // Update is called once per frame
    void Update()
    {
        CollisionCheckerControllers();
    }
    #endregion

    #region 手动更新方法
    // 手动触发地面检测更新（用于确保与其他脚本同步）
    public void ManualUpdate()
    {
        CollisionCheckerControllers();
    }
    #endregion

    #region 地面检测
    protected override void collisionChecker()
    {
        // 同步碰撞体检测距离(y轴)
        collisionCheckDistanceY = 0f - groundCheckDistance;
        // 地面检测
        groundChecker();
    }

    // 地面检测
    protected virtual void groundChecker()
    {
        if (groundCheckDistance <= 0)
        {
            _isGrounded = false;
            return;
        }
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, groundLayer);
        _isGrounded = hit.collider != null;
    }

    #endregion

    #region 获取状态
    //获取是否在地面上（保留方法以兼容旧代码，但推荐直接使用 isGrounded 属性）
    public virtual bool GetIsGrounded()
    {
        return _isGrounded;
    }

    //获取地面检测距离
    public virtual float GetGroundCheckDistance()
    {
        return groundCheckDistance;
    }

    //获取碰撞体检测层
    public virtual LayerMask GetGroundCheckLayer()
    {
        return groundLayer;
    }
    #endregion

    #region unity编辑器
    #if UNITY_EDITOR
    void OnValidate()
    {
        if (groundCheckConfig == null) return;
        collisionCheckDistanceY = 0f - groundCheckDistance;
    }
    #endif
    #endregion
}

public class groundCheckConfig
{
    // 地面检测距离
    public const float DEFAULT_GROUND_CHECK_DISTANCE = 1.81f;
}
