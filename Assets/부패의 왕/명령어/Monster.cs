using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Monster : MonoBehaviour
{
    Rigidbody2D rigid;
    public int nextMoce;
    Animator anim;
    SpriteRenderer spriteRenderer;

    public float MonsterHP = 200;
    public GameObject melee;
    public GameObject Range;
    public Transform pos;
    public Vector2 boxSize;
    public GameObject target;
    public GameObject target2;
    public int type;

    private float attackCooldown = 1f;
    bool isAttacking = false;
    private float nextAttackTime = 0f;

    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        Invoke("Think", 4);
    }

    void Update()
    {
        Collider2D[] collider2Ds = Physics2D.OverlapBoxAll(pos.position, boxSize, 0);

        foreach (Collider2D collider in collider2Ds)
        {
            if (collider.tag == "Player")
            {
                if (!isAttacking && Time.time >= nextAttackTime)
                {
                    Attack();
                }
            }
        }
    }

    void FixedUpdate()
    {
        rigid.linearVelocity = new Vector2(nextMoce, rigid.linearVelocity.y);

        Vector2 frontVec = new Vector2(rigid.position.x + nextMoce * 0.8f, rigid.position.y - 0.7f);
        Debug.DrawRay(frontVec, Vector3.down, new Color(0, 1, 0));
        RaycastHit2D rayHit = Physics2D.Raycast(frontVec, Vector3.down, 1, LayerMask.GetMask("Platform"));

        if (rayHit.collider == null)
        {
            Turn();
        }

        if (MonsterHP <= 0)
        {
            PlayAnimation(2);
            Invoke("Death", 0.5f);
        }

        Vector3 meleePosition = melee.transform.localPosition;

        if (nextMoce == 1)
        {
            meleePosition.x = Mathf.Abs(meleePosition.x);
        }
        else if (nextMoce == -1)
        {
            meleePosition.x = -Mathf.Abs(meleePosition.x);
        }
        melee.transform.localPosition = meleePosition;


        Vector3 RangePosition = Range.transform.localPosition;

        if (nextMoce == 1)
        {
            RangePosition.x = Mathf.Abs(RangePosition.x);
        }
        else if (nextMoce == -1)
        {
            RangePosition.x = -Mathf.Abs(RangePosition.x);
        }
        Range.transform.localPosition = RangePosition;


    }
    void Death()
    {
        target2.GetComponent<Gold>().GoldUp();
        Destroy(this.gameObject);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(pos.position, boxSize);
    }

    void Think()
    {
        nextMoce = Random.Range(-1, 2);

        float nextThinkTime = Random.Range(2f, 5f);
        Invoke("Think", nextThinkTime);

        anim.SetInteger("WalkSpeed", nextMoce);

        if (nextMoce != 0)
            spriteRenderer.flipX = nextMoce == 1;
    }

    void Turn()
    {
        nextMoce = nextMoce * -1;
        spriteRenderer.flipX = nextMoce == 1;
        CancelInvoke();
        Invoke("Think", 4);
    }

    public void TakeDamage(float damage)
    {
        MonsterHP -= damage;
    }

    private void Attack()
    {
        PlayAnimation(0);
        isAttacking = true;
        nextAttackTime = Time.time + attackCooldown;
        Invoke("Attack2", 0.9f); // animationDuration�� 0�� ������ �����Դϴ�.



    }
    //������ �� ����
    private void Attack2()
    {
        Collider2D[] collider2Ds = Physics2D.OverlapBoxAll(pos.position, boxSize, 0);

        foreach (Collider2D collider in collider2Ds)
        {
            if (collider.tag == "Player")
            {
                PlayAnimation(1);
                target.GetComponent<Hpbar>().Goblindamaged();
            }
        }
        isAttacking = false; // ������ ���� �� false�� ����
    }
    private void PlayAnimation(int atkNum)
    {
        anim.SetFloat("Blend", atkNum);
        anim.SetTrigger("A");
    }
    private IEnumerator ResetAttack()
    {
        // ��Ÿ�� ��ŭ ��� �� isAttacking ������ false�� �����Ͽ� �ٽ� ���� �����ϵ��� ����
        yield return new WaitForSeconds(attackCooldown);
        isAttacking = false;
    }
}
