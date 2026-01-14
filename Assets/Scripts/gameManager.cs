using UnityEngine;
using TMPro;

public class gameManager : MonoBehaviour
{
    [SerializeField] private GameOverMenu gameOverMenu;
    [SerializeField] private Sprite fruitSprite;
    [SerializeField] private snakeMove snakeScript;
    [SerializeField] private Vector2Int gameGridSize;
    public TextMeshProUGUI scoreTextLive;
    public Vector2 fruitPos; 
    private GameObject snake;
    private GameObject fruit;
    private bool isGameOver = false;
    public int score;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameGridSize = new Vector2Int(Mathf.FloorToInt(Camera.main.orthographicSize * 2f * Camera.main.aspect), Mathf.FloorToInt(Camera.main.orthographicSize * 2f));
        Camera.main.transform.position = new Vector3(Camera.main.orthographicSize * Camera.main.aspect, Camera.main.orthographicSize,-10);
        score = 0;
        SpawnFruit();
        fruitPos = fruit.transform.position - new Vector3(0.5f,0.5f,0);
        snake = GameObject.Find("Snake");
        
    }

    // Update is called once per frame
    void Update()
    {
      Vector2 snakePos = snake.transform.position;
      Vector2Int snakeGridPos = new Vector2Int(Mathf.FloorToInt(snakePos.x), Mathf.FloorToInt(snakePos.y));
      Vector2Int fruitGridPos = new Vector2Int(Mathf.FloorToInt(fruitPos.x), Mathf.FloorToInt(fruitPos.y));
      if(snakeGridPos == fruitGridPos)
        {
            EatFruit();
            AddScore();
            snakeScript.AddTail();
            SpawnFruit();
            fruitPos = fruit.transform.position - new Vector3(0.5f,0.5f,0);
        }   
        
        for(int i=1; i < snakeScript.tailSegments.Count; i++)
        {
            Vector2Int tailSegmentPos = new Vector2Int(Mathf.FloorToInt(snakeScript.tailSegments[i].transform.position.x),Mathf.FloorToInt(snakeScript.tailSegments[i].transform.position.y));
            if(snakeGridPos == tailSegmentPos && snakeScript.tailSegments[i].transform.position.z == snakeScript.tailSegments[0].transform.position.z && !isGameOver)
            {
                gameOver();
            }
        }
        if(snake.transform.position.x>= gameGridSize.x +1 || snake.transform.position.y>= gameGridSize.y || snake.transform.position.x<=-1 || snake.transform.position.y <= -1)
        {
            gameOver();
        } 
    }

    void SpawnFruit()
    {
        fruit = new GameObject("Fruit");
        fruit.transform.localScale = new Vector3(4,4,1);
        
        SpriteRenderer spriteRenderer =fruit.AddComponent<SpriteRenderer>();
        if(fruitSprite != null)
        {
            spriteRenderer.sprite = fruitSprite;
            spriteRenderer.color = Color.red;
        }
        Vector3 randPos;
        bool foodOnSnake;
        bool noSpace = false;
        do
        {
            foodOnSnake = false;
            randPos = new Vector3(Random.Range(0,gameGridSize.x) +0.5f, Random.Range(0,gameGridSize.y) +0.5f);
            if(gameGridSize.x * gameGridSize.y <= snakeScript.tailSegments.Count)
            {
                Debug.Log("No space to spawn fruit!");
                
                noSpace = true;
                break;
            }
            for(int i=0; i< snakeScript.tailSegments.Count; i++)
            {
                if(Mathf.FloorToInt(snakeScript.tailSegments[i].transform.position.x) == Mathf.FloorToInt(randPos.x) && Mathf.FloorToInt(snakeScript.tailSegments[i].transform.position.y) == Mathf.FloorToInt(randPos.y))     
                {
                    foodOnSnake = true;
                    break;
                }
            }
        }while(foodOnSnake);
        if(!noSpace)
        {
            fruit.transform.position =randPos;    
        }
    }

    void EatFruit()
    {

        Destroy(fruit);
        
    }

    void AddScore()
    {
        score += 1;
        scoreTextLive.text = "Score: " + score.ToString();
    }   

   void gameOver()
   {
        snake.GetComponent<snakeMove>().enabled = false;
        isGameOver = true;
        gameOverMenu.ActivateGameOverMenu(score);
   }
}