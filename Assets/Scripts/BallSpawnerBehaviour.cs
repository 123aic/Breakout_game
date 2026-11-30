using System.Collections;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class BallSpawnerBehaviour : MonoBehaviour
{
    public BallBehaviour ball;
  
    BallBehaviour[] ballClones;
    

    void Start()
    {
        ballClones = new BallBehaviour[5];
    }





    // Update is called once per frame 
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            SpawnBall();
            

        }
        else if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("SPACE PRESSED");

            for (int i = 0; i < ballClones.Length; i++)
            {
                if (ballClones[i] != null)
                    Destroy(ballClones[i].gameObject);
                ballClones[i] = null;
                
            }
            SpawnBall();

        }
    }



    private void SpawnBall()
    {
        for (int i = 0; i < ballClones.Length; i++)
        {
            if (ballClones[i] == null) // empty slot 
            {
                ballClones[i] = Instantiate(ball);
                ballClones[i].transform.position = transform.position;
                ballClones[i].gameObject.SetActive(true);
                return; // stop once we’ve filled one slot 
               
            }
        }

        Debug.Log("Array is full! No more balls.");
    }



}



