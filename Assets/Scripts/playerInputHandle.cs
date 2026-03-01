using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerInputHandle
{
    #region 玩家输入
    //玩家对象
    private Player player;

    //玩家输入
    [SerializeField]
    public float xInput {get;private set;} = 0f;
    [SerializeField]
    public float yInput {get;private set;} = 0f;
    [SerializeField]
    public bool isAttack {get;private set;} = false;
    [SerializeField]
    public bool isDash {get;private set;} = false;

    [SerializeField]
    public bool isJump {get;private set;} = false;


    #endregion
    // Start is called before the first frame update
    public void Initialize()
    {
        player = GameObject.Find("player").GetComponent<Player>();
        if(player != null)
        {
            xInput = 0f;
            yInput = 0f;
            isAttack = false;
            isDash = false;
            isJump = false;
        }
    }

    // Update is called once per frame
    public void Update()
    {
        xInput = Input.GetAxis("Horizontal");
        yInput = player.velocity.y;
        isAttack = Input.GetButtonDown("Attack");
        isDash = Input.GetButtonDown("Dash");
        isJump = Input.GetButtonDown("Jump");
    }
}
