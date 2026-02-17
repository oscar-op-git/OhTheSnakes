using UnityEngine;
using System.Collections.Generic;
public class SnakeMovement : MonoBehaviour
{
    public float moveInterval = 0.2f;
    float timer;
    private Vector2 direction = Vector2.right;
    private Vector2 inputDirection = Vector2.right;
    public Transform bodyPrefab;
    List<Transform> bodyParts = new List<Transform>();
    Rigidbody2D rb;
    private Food food;

    private KeyCode upKey;
    private KeyCode downKey;
    private KeyCode leftKey;
    private KeyCode rightKey;
    private GameMode currentMode;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    [System.Obsolete]
    void Start()
    {
        int mode = PlayerPrefs.GetInt("GAME_MODE", 0);
        currentMode = (GameMode)mode;
        transform.position = Vector3.zero;

        food = FindObjectOfType<Food>();

        if (food == null)
        {
            Debug.LogError("No se encontró Food en la escena");
            return;
        }

        food.RandomizePosition(bodyParts, transform.position);

        upKey = (KeyCode)System.Enum.Parse(typeof(KeyCode),
        PlayerPrefs.GetString("P1_Up", "W"));

        downKey = (KeyCode)System.Enum.Parse(typeof(KeyCode),
            PlayerPrefs.GetString("P1_Down", "S"));

        leftKey = (KeyCode)System.Enum.Parse(typeof(KeyCode),
            PlayerPrefs.GetString("P1_Left", "A"));

        rightKey = (KeyCode)System.Enum.Parse(typeof(KeyCode),
            PlayerPrefs.GetString("P1_Right", "D"));
    }


    void Update()
    {
        HandleInput();

        timer += Time.deltaTime;

        if (timer >= moveInterval)
        {
            timer = 0;
            Move();
        }

        if (Input.GetKeyDown(upKey) && direction != Vector2.down)
            direction = Vector2.up;
        else if (Input.GetKeyDown(downKey) && direction != Vector2.up)
            direction = Vector2.down;
        else if (Input.GetKeyDown(leftKey) && direction != Vector2.right)
            direction = Vector2.left;
        else if (Input.GetKeyDown(rightKey) && direction != Vector2.left)
            direction = Vector2.right;


    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.W) && direction != Vector2.down)
            inputDirection = Vector2.up;

        else if (Input.GetKeyDown(KeyCode.S) && direction != Vector2.up)
            inputDirection = Vector2.down;

        else if (Input.GetKeyDown(KeyCode.A) && direction != Vector2.right)
            inputDirection = Vector2.left;

        else if (Input.GetKeyDown(KeyCode.D) && direction != Vector2.left)
            inputDirection = Vector2.right;
    }

    void Move()
    {
        //  Aplicar la dirección ingresada
        direction = inputDirection;

        //  Guardar posición actual de la cabeza
        Vector3 previousPosition = transform.position;

        //  Mover la cabeza una unidad en el grid
        transform.position += new Vector3(direction.x, direction.y, 0);

        Vector3 pos = transform.position;

        if (currentMode == GameMode.Walls)
        {
            if (pos.x > 8 || pos.x < -8 ||
                pos.y > 4 || pos.y < -4)
            {
                Debug.Log("Game Over - Wall");
                GameManager.Instance.GameOver();
                return;
            }
        }
        else // NoWalls
        {
            if (pos.x > 8) pos.x = -8;
            else if (pos.x < -8) pos.x = 8;

            if (pos.y > 4) pos.y = -4;
            else if (pos.y < -4) pos.y = 4;

            transform.position = pos;
        }



        //  Mover cada parte del cuerpo siguiendo a la anterior
        for (int i = 0; i < bodyParts.Count; i++)
        {
            Vector3 temp = bodyParts[i].position;
            bodyParts[i].position = previousPosition;
            previousPosition = temp;
        }

        //  Detectar colisión con el propio cuerpo
        for (int i = 0; i < bodyParts.Count; i++)
        {
            if (transform.position == bodyParts[i].position)
            {
                Debug.Log("Game Over - Self Collision");
                GameManager.Instance.GameOver();
                return; // detener ejecución
            }
        }

        //  Detectar límites del mapa (USA SOLO UNO, no dos)
        if (transform.position.x > 8 || transform.position.x < -8 ||
            transform.position.y > 4 || transform.position.y < -4)
        {
            Debug.Log("Game Over - Wall");
            GameManager.Instance.GameOver();
            return;
        }

        //  Detectar comida SOLO si pisa exactamente la celda
        if (transform.position == food.transform.position)
        {
            Grow();
            food.RandomizePosition(bodyParts, transform.position);
        }
    }


    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            Debug.Log("Game Over");
            Time.timeScale = 0;
        }
    }



    void Grow()
    {
        GameManager.Instance.AddPoint();

        Transform newPart = Instantiate(bodyPrefab);

        if (bodyParts.Count == 0)
            newPart.position = transform.position;
        else
            newPart.position = bodyParts[bodyParts.Count - 1].position;

        bodyParts.Add(newPart);

    }
}
