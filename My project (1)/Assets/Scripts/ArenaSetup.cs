using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArenaSetup : MonoBehaviour
{
    public Transform wall, floor, pipes, display, wallLights;

    public bool wallReady = false, floorReady = false, pipeReady = false, lightsReady = false;

    // Start is called before the first frame update
    void Start()
    {

        GameManager.arenaReady = false;

        wall.position = new Vector3(0, 25, 0);
        floor.position = new Vector3(0, -25, 0);
        pipes.position = new Vector3(-40, 0, 0);
        wallLights.position = new Vector3(40, 0, 0);

        display.position = new Vector3(0, 6, 0);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (GameManager.gameStart)
        {

            if(wall.position.y > 0)
            {
                wall.Translate(new Vector3(0, -0.6f, 0));
            }
            else
            {
                wall.position = new Vector3(0, 0, 0);
                wallReady = true;
            }

            if (floor.position.y < 0)
            {
                floor.Translate(new Vector3(0, 0.5f, 0));
            }
            else
            {
                floor.position = new Vector3(0, 0, 0);
                floorReady = true;
            }

            if (pipes.position.x < 0)
            {
                pipes.Translate(new Vector3(1, 0, 0));
            }
            else
            {
                pipes.position = new Vector3(0, 0, 0);
                pipeReady = true;
            }

            if (wallLights.position.x > 0)
            {
                wallLights.Translate(new Vector3(-1.2f, 0, 0));
            }
            else
            {
                wallLights.position = new Vector3(0, 0, 0);
                lightsReady = true;
            }

            if(wallReady && floorReady && pipeReady && lightsReady)
            {
                if(display.position.y > 0)
                {
                    display.Translate(new Vector3(0, -0.1f, 0));
                    GameManager.arenaReady = true;
                }
                else
                {
                    display.position = Vector3.zero;
                    

                    this.GetComponent<ArenaSetup>().enabled = false;
                }
            }

        }
    }
}
