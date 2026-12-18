using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    private int currHp, totHp = 30;
    public bool canAttack = false;

    public Animator playerAnim;

    

    // Start is called before the first frame update
    void Start()
    {

        transform.position = new Vector3(24, transform.position.y, 0);

        currHp = totHp;
    }

    // Update is called once per frame
    void FixedUpdate()
    {

        if (GameManager.playerReady && !GameManager.enemyReady)
        {


            if (transform.position.x > 12)
            {

                transform.Translate(Vector3.left * 0.2f);
            }
            else
            {
                transform.position = new Vector3(12, transform.position.y, 0);


                GameManager.enemyReady = true;
            }
        }
    }

    private void Update()
    {
        if(GameManager.currTurn == GameManager.Turns.enAttack && canAttack)
        {
            GameManager.enWait++;

            if(GameManager.enWait >= 120)
            {
                canAttack = false;
            }
            
        }       
    }
}
