using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class CatBrainCEO : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CatBrain dataCollector;
    [SerializeField] private MovePlayer dogController;
    [SerializeField] private Transform dog;

    [SerializeField] private GameObject gameOver;

    [SerializeField] private Transform cat;

    [Header("Neural Network Settings")]
    [SerializeField] private int inputNeurons = 8;
    [SerializeField] private int hiddenNeurons = 12;
    [SerializeField] private int outputNeurons = 9;

    [Header("Training Settings")]
    [SerializeField] private int epochs = 200;
    [SerializeField] private float learningRate = 0.01f;

    [Header("Movement Settings")]
    [SerializeField] private float catSpeed = 3f;
    [SerializeField] private float decisionInterval = 0.2f;
    [SerializeField] private float predictionHorizon = 0.8f;

    [Header("Arena Settings")]
    [SerializeField] private float arenaHalfWidth = 8f;
    [SerializeField] private float arenaHalfHeight = 5f;

    private NeuralNetwork network;
    private Rigidbody2D catRigidbody;

    private bool isTrained = false;

    private float decisionTimer;

    private Vector2 movementDirection;

    private void Awake()
    {
        network = new NeuralNetwork(
            inputNeurons,
            hiddenNeurons,
            outputNeurons
        );

        catRigidbody = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        ChooseRandomDirection();
    }

    private void Update()
    {
        // Pressione T para treinar a rede neural.
        if (Input.GetKeyDown(KeyCode.T))
        {
            TrainNetwork();
        }

        decisionTimer += Time.deltaTime;

        if (decisionTimer >= decisionInterval)
        {
            decisionTimer = 0f;

            if (isTrained)
            {
                ChooseEscapeDirection();
            }
            else
            {
                ChooseRandomDirection();
            }
        }
    }

    private void FixedUpdate()
    {
        // Mantém a velocidade constante.
        catRigidbody.linearVelocity = movementDirection * catSpeed;

        // Impede que o gato saia da arena.
        Vector2 position = catRigidbody.position;

        position.x = Mathf.Clamp(
            position.x,
            -arenaHalfWidth,
            arenaHalfWidth
        );

        position.y = Mathf.Clamp(
            position.y,
            -arenaHalfHeight,
            arenaHalfHeight
        );

        catRigidbody.position = position;
    }

    // Escolhe uma direção aleatória.
    private void ChooseRandomDirection()
    {
        movementDirection = Random.insideUnitCircle.normalized;

        if (movementDirection.sqrMagnitude < 0.01f)
        {
            movementDirection = Vector2.right;
        }
    }

    // Utiliza a rede neural para escapar do cachorro.
    private void ChooseEscapeDirection()
    {
        if (dataCollector == null || dog == null)
        {
            ChooseRandomDirection();
            return;
        }

        float[] inputs = dataCollector.GetLatestInputs();

        if (inputs == null)
        {
            ChooseRandomDirection();
            return;
        }

        // Prevê a próxima direção do cachorro.
        int prediction = network.Predict(inputs);

        Vector2 predictedDirection = GetDirectionFromClass(prediction);

        // Se o cachorro estiver parado, considera sua posição atual.
        if (predictedDirection.sqrMagnitude < 0.01f)
        {
            predictedDirection = dogController.currentVelocity.normalized;
        }

        // Calcula a posição futura estimada do cachorro.
        Vector2 predictedDogPosition =
            (Vector2)dog.position +
            predictedDirection *
            dogController.MOVEMENT_SPEED *
            predictionHorizon;

        // Calcula a direção contrária à posição prevista.
        Vector2 escapeDirection =
            (Vector2)transform.position - predictedDogPosition;

        // Se não houver uma direção válida, tenta fugir da posição atual.
        if (escapeDirection.sqrMagnitude < 0.01f)
        {
            escapeDirection =
                (Vector2)transform.position - (Vector2)dog.position;
        }

        // Normaliza para manter a velocidade constante.
        movementDirection = escapeDirection.normalized;

        if (movementDirection.sqrMagnitude < 0.01f)
        {
            ChooseRandomDirection();
        }
    }

    // Converte a classe prevista em um vetor de direção.
    private Vector2 GetDirectionFromClass(int movement)
    {
        switch (movement)
        {
            case 0: return Vector2.zero;
            case 1: return Vector2.up;
            case 2: return Vector2.down;
            case 3: return Vector2.left;
            case 4: return Vector2.right;
            case 5: return new Vector2(-1, 1).normalized;
            case 6: return new Vector2(1, 1).normalized;
            case 7: return new Vector2(-1, -1).normalized;
            case 8: return new Vector2(1, -1).normalized;

            default: return Vector2.zero;
        }
    }

    public void TrainNetwork()
    {
        if (dataCollector == null)
        {
            Debug.LogError("Data Collector not assigned!");
            return;
        }

        var amostras = dataCollector.amostras;

        if (amostras.Count < 50)
        {
            Debug.LogWarning(
                "Not enough samples! Collect at least 50."
            );
            return;
        }

        float[][] inputs = new float[amostras.Count][];
        int[] targets = new int[amostras.Count];

        for (int i = 0; i < amostras.Count; i++)
        {
            inputs[i] = amostras[i].inputs;
            targets[i] = amostras[i].targetClass;
        }

        Debug.Log("Starting neural network training...");

        network.Train(
            inputs,
            targets,
            epochs,
            learningRate
        );

        isTrained = true;

        CalculateTrainingAccuracy(inputs, targets);

        Debug.Log("Neural network training completed!");
        Debug.Log("Cat AI is now using learned behavior!");
        gameOver.gameObject.SetActive(false);
        Pegou2();
    }

    public void Pegou2()
  {
    cat.position = new Vector3(-4, 0, 0);
  }

    private void CalculateTrainingAccuracy(
        float[][] inputs,
        int[] targets)
    {
        int correctPredictions = 0;

        for (int i = 0; i < inputs.Length; i++)
        {
            int prediction = network.Predict(inputs[i]);

            if (prediction == targets[i])
            {
                correctPredictions++;
            }
        }

        float accuracy =
            (float)correctPredictions / inputs.Length * 100f;

        Debug.Log(
            "Training accuracy: " + accuracy.ToString("F2") + "%"
        );
    }

    public void TestPrediction()
    {
        if (!isTrained)
        {
            Debug.LogWarning("Train the neural network first!");
            return;
        }

        float[] inputs = dataCollector.GetLatestInputs();

        if (inputs == null)
            return;

        int prediction = network.Predict(inputs);

        float[] probabilities =
            network.PredictProbabilities(inputs);

        Debug.Log("Predicted movement: " + prediction);

        Debug.Log(
            "Prediction confidence: " +
            (probabilities[prediction] * 100f).ToString("F2") + "%"
        );
    }
}
