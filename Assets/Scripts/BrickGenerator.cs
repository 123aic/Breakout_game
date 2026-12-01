using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BrickGenerator : MonoBehaviour
{
    public GameObject[] brickPrefabs;
    public BatBehaviour scoreManager;
    public AudioSource THESOURCE;
    public AudioClip CLICK;
    public AudioClip HOORAY;
    public float messageDuration = 2f;
    private bool showingMessage = false;


    public Image image;

    IEnumerator ShowRowCleared()
    {
        showingMessage = true;

        image.gameObject.SetActive(true);

        yield return new WaitForSeconds(messageDuration);

        image.gameObject.SetActive(false);

        showingMessage = false;
    }

    private int nextResetScore = 28;

    public int columns = 7;
    public int rows = 4;

    public float spacingX = 2.4f;
    public float spacingY = 1.2f;

    private bool bricksGenerated = false;
    private bool levelResetting = false;

    private List<GameObject> spawnedBricks = new List<GameObject>();

    void Update()
    {
        // Initial brick generation
        if (!bricksGenerated)
        {
            GenerateBricks();
            bricksGenerated = true;
        }

        // Reset every time another 28 points are earned
        if (scoreManager.GetScore() >= nextResetScore)
        {
            THESOURCE.PlayOneShot(HOORAY);
            ResetBricks();
            GenerateBricks();

           
            //that boy needs therapy
            if (!showingMessage)
            {
                StartCoroutine(ShowRowCleared());
            }

            bricksGenerated = true;
            

            nextResetScore += 28;
        }
    }

    private void GenerateBricks()
    {
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                Vector3 position = transform.position +
                    new Vector3(col * spacingX, -row * spacingY, 0);

                GameObject prefab = brickPrefabs[row % brickPrefabs.Length];

                GameObject newBrick = Instantiate(
                    prefab, position, Quaternion.identity
                );

                spawnedBricks.Add(newBrick);
                THESOURCE.PlayOneShot(CLICK);
            }
        }
    }

    public void ResetBricks()
    {
        foreach (GameObject brick in spawnedBricks)
        {
            if (brick != null)
            {
                Destroy(brick);
            }
        }

        spawnedBricks.Clear();
        bricksGenerated = false;
    }
}





