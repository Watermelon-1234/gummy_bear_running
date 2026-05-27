using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BearTrap : MonoBehaviour
{
    // Start is called before the first frame update
    private Animator anim; 

    void Start()
    {
        // 遊戲開始時，自動抓取掛在同一個物件上的 Animator
        anim = GetComponent<Animator>(); 
    }

    // 當有東西踏入觸發區域時執行
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("踩到啦！");
        // 檢查踏進來的是不是主角（假設主角的 Tag 叫 "Player"）
        if (collision.CompareTag("Player"))
        {
            // 觸發剛剛在 Animator 設定的開關，讓動畫播放！
            anim.SetTrigger("TriggerTrap");

            // (選填) 這裡可以順便寫扣血、扣移動速度等逻辑
            Debug.Log("踩到陷阱啦！");
        }
    }
}
