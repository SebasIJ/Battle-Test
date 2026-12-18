using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static bool arenaReady;
    public static bool gameStart = false;
    public static bool playerReady = false;
    public static bool enemyReady = false;
    public static int turnNum = 1;
    public static int enWait = 0;
    public Button startButton;

    public TextMeshPro currHP, maxHP, currBP, maxBP;
    public enum Turns
    {
    
        plAttack,
        plMagic,
        enAttack,
        notReady
    
    } //plAttack, plMagic, enAttack

    public static Turns currTurn = Turns.notReady;

    public PlayerScript player;
    public EnemyScript enemy;

    public void Started()
    {
        gameStart = true;
    }

    // Start is called before the first frame update
    void Start()
    {
        maxHP.text = "/" + player.totHp;
        maxBP.text = "/" + player.totBp;
    }

    // Update is called once per frame
    void Update()
    {
        if (!gameStart && Input.GetKeyDown(KeyCode.Return))
        {
            startButton.onClick.Invoke();
        }

        if(playerReady && enemyReady && currTurn == Turns.notReady)
        {
            currTurn = Turns.plAttack;
            player.canAttack = true;
            player.canCast = true;
            enemy.canAttack = true;
        }

        TurnLogic();
        HudSetup();
    }


    private void TurnLogic()
    {
        //Player physical move -> Player magic move -> Enemy move
        if (currTurn == Turns.plAttack && !player.canAttack && player.canCast)
        {
            currTurn = Turns.plMagic;
            player.selectionID = 0;
        }
        else if (currTurn == Turns.plMagic && !player.canCast && !player.canAttack)
        {
            currTurn = Turns.enAttack;
            player.selectionID = 0;
        }
        else if (currTurn == Turns.enAttack && !enemy.canAttack)
        {
            currTurn = Turns.plAttack;
            player.canAttack = true;
            player.canCast = true;
            player.selectionID = 0;
            enemy.canAttack = true;
            turnNum++;
            enWait = 0;
        }
    }


    private void HudSetup()
    {
        currHP.text = player.currHp.ToString();
        currBP.text = player.currBp.ToString();
    }
}
