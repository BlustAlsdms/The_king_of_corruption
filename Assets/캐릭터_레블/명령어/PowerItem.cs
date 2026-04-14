using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PowerItem : MonoBehaviour
{
 public GameObject target;
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(this.gameObject);
            target.GetComponent<Lable_Walking>().Powerup();
            AttackShame.Attack_Shamel += 10;
        }
    }
}
