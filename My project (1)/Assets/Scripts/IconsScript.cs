using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IconsScript : MonoBehaviour
{
    public PlayerScript player;
    GameObject[] IconArray;
    // Start is called before the first frame update
    void Start()
    {
        IconArray = new GameObject[transform.childCount];

        for(int i=0; i<IconArray.Length; i++)
        {
            IconArray[i] = transform.GetChild(i).gameObject;
        }

    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < IconArray.Length; i++)
        {
            GameObject gear = IconArray[i].transform.GetChild(0).gameObject;

            gear.GetComponent<SpriteRenderer>().color = Color.white;

            if(i == player.selectionID)
            {
                gear.GetComponent<SpriteRenderer>().color = Color.yellow;
            }
        }

        if(Input.GetKeyDown(KeyCode.LeftArrow) && player.selectionID > 0 && !player.confirm)
        {
            player.selectionID--;
        }
        else if(Input.GetKeyDown(KeyCode.LeftArrow) && !player.confirm)
        {
            player.selectionID = IconArray.Length - 1;
        }

        if (Input.GetKeyDown(KeyCode.RightArrow) && player.selectionID < IconArray.Length-1 && !player.confirm)
        {
            player.selectionID++;
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow) && !player.confirm)
        {
            player.selectionID = 0;
        }
    }

}
