using UnityEngine;
using TMPro;
using UnityEngine.SocialPlatforms.Impl;
public class BatBehaviour : MonoBehaviour



{

    float speed = 5f;
    int score = 0;
    public TextMeshProUGUI scoreText;
    public BrickGenerator brickGenerator;

    public int GetScore()
    {
        return score;
    }



    void Update()
        
    {
       
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.localPosition += Vector3.left * speed * Time.deltaTime;
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.localPosition += Vector3.right * speed * Time.deltaTime;
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ResetScore();
            
        }
    }
    public void IncreaseScore()
    {
        score++;
        scoreText.text = "Your Score is... - " + score;

        
    }

    public void ResetScore()
    {
        score = 0;
        scoreText.text = "Your Score is... -  0";

        brickGenerator.ResetBricks();
    }


}
