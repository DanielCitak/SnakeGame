
using System.Collections.Generic;
using UnityEngine;

public class snakeMove : MonoBehaviour
{
    [SerializeField] private Sprite snakeSprite;
    private Vector2Int direction;
    private bool directionSelect = false;
    
    public List<GameObject> tailSegments = new List<GameObject>();
    private List<Vector3> previousTailSegmentsPositions = new List<Vector3>();
    private float timer;
    
    private float maxTimer = 0.15f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tailSegments.Add(GameObject.Find("SnakeHead"));
    }

    // Update is called once per frame
    void Update()
    {
        UpdatePreviousTailPositions();
        timer += Time.deltaTime;
        if (timer >= maxTimer)
        {
            transform.position += new Vector3(direction.x, direction.y, 0);
            directionSelect = false;
            timer -= maxTimer;
            handleTailMovement();
        }
        handleDirectionChange(directionSelect);
        

        

    }
    void handleDirectionChange(bool directionSelected)
    {
        // Change direction based on WASD input
        
        if (!directionSelected)
        {
            if (Input.GetKeyDown(KeyCode.W) && direction != Vector2Int.down)
            {
                directionSelect = true;
                direction = Vector2Int.up;
            }
            else if (Input.GetKeyDown(KeyCode.S) && direction != Vector2Int.up)
            {
                directionSelect = true;
                direction = Vector2Int.down;
            }
            else if (Input.GetKeyDown(KeyCode.A) && direction != Vector2Int.right)
            {
                directionSelect = true;
                direction = Vector2Int.left;
            }
            else if (Input.GetKeyDown(KeyCode.D) && direction != Vector2Int.left)
            {
                directionSelect = true;
                direction = Vector2Int.right;
            }
        }
    }

    void handleTailMovement()
    {
        

        for(int i=1; i< tailSegments.Count; i++)
        {
            tailSegments[i].transform.position = previousTailSegmentsPositions[i - 1];
        }
        
    }

     public void AddTail()
    {
        
        GameObject tailSegment = new GameObject("TailSegment");
        SpriteRenderer spriteRenderer = tailSegment.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = snakeSprite;
        tailSegment.transform.localScale = new Vector3(0.7f,0.7f);
        Vector2 tailPos = new Vector2(Mathf.FloorToInt(tailSegments[tailSegments.Count -1].transform.position.x) +0.5f, Mathf.FloorToInt(tailSegments[tailSegments.Count -1].transform.position.y)+0.5f) ;
        tailSegment.transform.position = new Vector3(tailPos.x, tailPos.y,5);
        tailSegments.Add(tailSegment);
        
    }

    void UpdatePreviousTailPositions()
    {
        for (int i = 0; i < tailSegments.Count; i++)
        {
            if(tailSegments.Count > previousTailSegmentsPositions.Count)
            {
                previousTailSegmentsPositions.Add(tailSegments[tailSegments.Count-1].transform.position);
            }
            else
            {
                previousTailSegmentsPositions[i] = tailSegments[i].transform.position;
            }
            
        }
    }
}
