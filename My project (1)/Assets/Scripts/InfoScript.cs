using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InfoScript : MonoBehaviour
{
    public PlayerScript player;
    public TextMeshPro infoText;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player.confirm)
        {
            if(GameManager.currTurn == GameManager.Turns.plAttack)
            {

                switch(player.selectionID)
                {
                    case 0:

                        infoText.text = "Attack any enemy with a Jump kick";
                        break;

                    case 1:

                        infoText.text = "Attack a grounded enemy with a strong kick";
                        break;

                    case 2:

                        infoText.text = "Skip attack turn to charge Battery Points";
                        break;
                }

            }
            else if (GameManager.currTurn == GameManager.Turns.plMagic)
            {
                switch (player.selectionID)
                {
                    case 0:

                        infoText.text = "10 BP/ Attack all enemies with lightning";
                        break;

                    case 1:

                        infoText.text = "15 BP/ Heal yourself";
                        break;

                    case 2:

                        infoText.text = "15 BP/ Increased power for next attack turn";
                        break;

                    case 3:

                        infoText.text = "Do nothing";
                        break;
                }
            }

            if(transform.position.y < 0.2f)
            {
                transform.Translate(Vector3.down * 0.1f);
            }


        }
        else
        {
            if (transform.position.y > -4f)
            {
                transform.Translate(Vector3.up * 0.1f);
            }
        }
    }
}
