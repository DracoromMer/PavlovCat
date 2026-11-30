using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatBrain : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private MovePlayer dogController;
    [SerializeField] private Transform dog;

    [SerializeField] private Transform cat;
    [SerializeField] private float intervaloAmostra = 0.25f;
    [SerializeField] private float arenaHalfWidth = 8f;
    [SerializeField] private float arenaHalfHeight = 5f;

    [System.Serializable]
    public class amostraTreino
    {
        public float[] inputs;
        public int targetClass;

        public amostraTreino(float[] inputs, int targetClass)
        {
            this.inputs = inputs;
            this.targetClass = targetClass;
        }
    }

    public List<amostraTreino> amostras = new List<amostraTreino>();

    private float timer;

    private Vector2 previousDirection;
    private float[] pendingInputs;
    private bool hasPendingSample = false;
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if(timer >= intervaloAmostra)
        {
        timer = 0f;
        ColetarAmostra();
        }
    }

    private void ColetarAmostra()
    {
        Vector2 currentDirection = dogController.currentDirection;

        if (hasPendingSample)
        {
            int target = ClassifyDirection(currentDirection);

            amostras.Add(new amostraTreino(pendingInputs, target));

            if (amostras.Count % 20 == 0)
            {
                Debug.Log("Amostras de Treinamento coletadas: " + amostras.Count);
            }
        }
        float speed = Mathf.Max(dogController.MOVEMENT_SPEED, 0,001f);

        Vector2 velocity = dogController.currentVelocity / speed;

        Vector2 distancia = (Vector2)cat.position - (Vector2)dog.position;

        float distanciaX = Mathf.Clamp(distancia.x / arenaHalfWidth, -1f, 1f);
        float distanciaY = Mathf.Clamp(distancia.y / arenaHalfHeight, -1f, 1f);

         pendingInputs = new float[]
        {
            velocity.x,
            velocity.y,

            currentDirection.x,
            currentDirection.y,

            previousDirection.x,
            previousDirection.y,

            distanciaX,
            distanciaY
        };

        previousDirection = currentDirection;

        hasPendingSample = true;


    }

    public float[] GetLatestInputs()
{
    if (pendingInputs == null)
        return null;

    return (float[])pendingInputs.Clone();
}
    private int ClassifyDirection(Vector2 direction)
    {
        if (direction.magnitude < 0.1f)
            return 0;

        bool right = direction.x > 0.1f;
        bool left = direction.x < -0.1f;
        bool up = direction.y > 0.1f;
        bool down = direction.y < -0.1f;

        if (up && left) return 5;
        if (up && right) return 6;
        if (down && left) return 7;
        if (down && right) return 8;

        if (up) return 1;
        if (down) return 2;
        if (left) return 3;
        if (right) return 4;

        return 0;
    }
}
