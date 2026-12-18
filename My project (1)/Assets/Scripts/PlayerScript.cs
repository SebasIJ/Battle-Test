using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public int currHp, totHp = 30, currBp, totBp = 50;
    public int selectionID = 0;
    public bool canAttack = false;
    public bool canCast = false;
    public bool confirm = false;

    public Animator playerAnim;

    public GameObject attackIcons;
    public GameObject castIcons;

    // Start is called before the first frame update
    void Start()
    {
        playerAnim = GetComponent<Animator>();
        playerAnim.SetTrigger("Walk");

        transform.position = new Vector3(-24, transform.position.y, 0);

        currHp = totHp;
        currBp = 0;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        playerAnim.SetInteger("Idle", currHp);

        if (GameManager.arenaReady && !GameManager.playerReady)
        {
            

            if (transform.position.x < -12)
            {
                
                transform.Translate(Vector3.right * 0.2f);
            }
            else
            {
                transform.position = new Vector3(-12, transform.position.y, 0);
                playerAnim.SetTrigger("IdleBool");

                GameManager.playerReady = true;
            }
        }
    }

    private void Update()
    {

        IconManage();

        MenuSelect();

    }

    private void IconManage()
    {
        if (GameManager.currTurn == GameManager.Turns.plAttack && canAttack)
        {
            attackIcons.SetActive(true);
        }
        else if (GameManager.currTurn == GameManager.Turns.plMagic && canCast)
        {
            attackIcons.SetActive(false);
            castIcons.SetActive(true);
        }
        else
        {
            attackIcons.SetActive(false);
            castIcons.SetActive(false);
        }
    }

    private void MenuSelect()
    {        

        if (confirm)
        {
            if (Input.GetKeyDown(KeyCode.C))
            {
                confirm = false;
            }

            if (GameManager.currTurn == GameManager.Turns.plAttack)
            {

                if (Input.GetKeyDown(KeyCode.X))
                {
                    canAttack = false;
                    confirm = false;
                }

            }
            else if (GameManager.currTurn == GameManager.Turns.plMagic)
            {

                if (Input.GetKeyDown(KeyCode.X))
                {
                    canCast = false;
                    confirm = false;
                }

            }
        }


        if (Input.GetKeyDown(KeyCode.X) && GameManager.currTurn == GameManager.Turns.plAttack && canAttack)
        {
            //canAttack = false;
            confirm = true;
        }
        else if (Input.GetKeyDown(KeyCode.X) && GameManager.currTurn == GameManager.Turns.plMagic && canCast)
        {
            //canCast = false;
            confirm = true;
        }
    }
}
