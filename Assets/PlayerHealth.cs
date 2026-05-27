using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    // Start is called before the first frame update
    private Rigidbody2D rb;
    private Animator anim;
    public enum health { Healthy, Injured, Dead }
    
    [Header("目前狀態")]
    public health currentStatus = health.Healthy;

    private move movement; // 如果受傷會影響移動（例如不能跳），需要調用移動腳本

    void Start()
    {
        rb=GetComponent<Rigidbody2D>();
        anim=GetComponent<Animator>();
        movement = GetComponent<move>();
        
        // 遊戲開始時初始化為健康狀態
        SetStatus(health.Healthy);
    }

    // 核心方法：用來改變玩家的狀態、外貌動畫與行為限制
    public void SetStatus(health newStatus)
    {
        currentStatus = newStatus;

        switch (currentStatus)
        {
            case health.Healthy:
                Debug.Log("小熊軟糖現在非常健康！");
                anim.SetInteger("health", 0); // 告訴 Animator 播健康走路
                if (movement != null) movement.SetCanJump(true); // 雙腳健全，可以跳躍
                break;

            case health.Injured:
                Debug.Log("哎呀！小熊軟糖斷了一條腿！");
                anim.SetInteger("health", 1); // 告訴 Animator 播斷腿走路
                if (movement != null) movement.SetCanJump(false); // 斷腿狀態，禁止跳躍
                break;

            case health.Dead:
                Debug.Log("小熊軟糖融化/死掉了...");
                anim.SetInteger("health", 2); // 告訴 Animator 播死亡動畫
                HandleDeath();
                break;
        }
    }

    // 受到傷害（踩到捕獸夾時調用）
    public void TakeDamage()
    {
        if (currentStatus == health.Healthy)
        {
            SetStatus(health.Injured);
        }
        else if (currentStatus == health.Injured)
        {
            SetStatus(health.Dead);
        }
    }

    // 吃糖果補血（吃到糖果時調用）
    public void Heal()
    {
        // 只有在斷腿狀態下吃糖果才有反應（如果本來就健康就不用變）
        if (currentStatus == health.Injured)
        {
            SetStatus(health.Healthy);
        }
    }

    private void HandleDeath()
    {
        // 處理死亡邏輯，例如：禁止移動、跳出結束畫面
        if (movement != null)
        {
            movement.enabled = false; // 關閉移動腳本
        }
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 1. 踩到捕獸夾
        if (collision.CompareTag("trap"))
        {
            TakeDamage();
            // 可以順便寫：播放受傷音效、或是讓捕獸夾播「啪」一下的夾住動畫
        }
        
        // 2. 吃糖果
        if (collision.CompareTag("candy"))
        {
            Heal();
            Destroy(collision.gameObject); // 吃掉糖果，糖果消失
        }
    }
    
}
