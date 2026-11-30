
using System;

public class NeuralNetwork
{
    private int inputSize;
    private int hiddenSize;
    private int outputSize;

    // Weights and biases
    private float[,] weightsInputHidden;
    private float[,] weightsHiddenOutput;

    private float[] biasHidden;
    private float[] biasOutput;

    private Random random = new Random();

    public NeuralNetwork(int inputSize, int hiddenSize, int outputSize)
    {
        this.inputSize = inputSize;
        this.hiddenSize = hiddenSize;
        this.outputSize = outputSize;

        weightsInputHidden = new float[hiddenSize, inputSize];
        weightsHiddenOutput = new float[outputSize, hiddenSize];

        biasHidden = new float[hiddenSize];
        biasOutput = new float[outputSize];

        InitializeWeights();
    }

    // Initialize weights using He initialization
    private void InitializeWeights()
    {
        float inputScale = (float)Math.Sqrt(2.0 / inputSize);
        float hiddenScale = (float)Math.Sqrt(2.0 / hiddenSize);

        for (int h = 0; h < hiddenSize; h++)
        {
            for (int i = 0; i < inputSize; i++)
            {
                weightsInputHidden[h, i] =
                    NextGaussian() * inputScale;
            }
        }

        for (int o = 0; o < outputSize; o++)
        {
            for (int h = 0; h < hiddenSize; h++)
            {
                weightsHiddenOutput[o, h] =
                    NextGaussian() * hiddenScale;
            }
        }
    }

    // Generate normally distributed random numbers
    private float NextGaussian()
    {
        double u1 = 1.0 - random.NextDouble();
        double u2 = 1.0 - random.NextDouble();

        double value = Math.Sqrt(-2.0 * Math.Log(u1)) *
                       Math.Cos(2.0 * Math.PI * u2);

        return (float)value;
    }

    // ReLU activation function
    private float ReLU(float value)
    {
        return Math.Max(0f, value);
    }

    // Forward propagation
    private float[] Forward(
        float[] inputs,
        out float[] hidden
    )
    {
        hidden = new float[hiddenSize];

        // Input layer to hidden layer
        for (int h = 0; h < hiddenSize; h++)
        {
            float sum = biasHidden[h];

            for (int i = 0; i < inputSize; i++)
            {
                sum += inputs[i] * weightsInputHidden[h, i];
            }

            hidden[h] = ReLU(sum);
        }

        // Hidden layer to output layer
        float[] output = new float[outputSize];

        for (int o = 0; o < outputSize; o++)
        {
            float sum = biasOutput[o];

            for (int h = 0; h < hiddenSize; h++)
            {
                sum += hidden[h] * weightsHiddenOutput[o, h];
            }

            output[o] = sum;
        }

        return Softmax(output);
    }

    // Softmax activation function
    private float[] Softmax(float[] values)
    {
        float[] probabilities = new float[outputSize];

        float maxValue = values[0];

        for (int i = 1; i < outputSize; i++)
        {
            maxValue = Math.Max(maxValue, values[i]);
        }

        float sum = 0f;

        for (int i = 0; i < outputSize; i++)
        {
            probabilities[i] =
                (float)Math.Exp(values[i] - maxValue);

            sum += probabilities[i];
        }

        for (int i = 0; i < outputSize; i++)
        {
            probabilities[i] /= sum;
        }

        return probabilities;
    }

    // Train the network
    public void Train(
        float[][] inputs,
        int[] targets,
        int epochs,
        float learningRate
    )
    {
        int[] order = new int[inputs.Length];

        for (int i = 0; i < order.Length; i++)
        {
            order[i] = i;
        }

        for (int epoch = 0; epoch < epochs; epoch++)
        {
            // Shuffle training examples
            for (int i = order.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);

                int temp = order[i];
                order[i] = order[j];
                order[j] = temp;
            }

            for (int n = 0; n < order.Length; n++)
            {
                int sampleIndex = order[n];

                TrainSample(
                    inputs[sampleIndex],
                    targets[sampleIndex],
                    learningRate
                );
            }
        }
    }

    // Backpropagation for one training example
    private void TrainSample(
        float[] inputs,
        int target,
        float learningRate
    )
    {
        // Forward propagation
        float[] hidden;
        float[] output = Forward(inputs, out hidden);

        // Output layer error
        float[] outputDelta = new float[outputSize];

        for (int o = 0; o < outputSize; o++)
        {
            float expected = (o == target) ? 1f : 0f;

            outputDelta[o] = output[o] - expected;
        }

        // Hidden layer error
        float[] hiddenDelta = new float[hiddenSize];

        for (int h = 0; h < hiddenSize; h++)
        {
            float error = 0f;

            for (int o = 0; o < outputSize; o++)
            {
                error += outputDelta[o] *
                         weightsHiddenOutput[o, h];
            }

            // Derivative of ReLU
            hiddenDelta[h] = hidden[h] > 0f ? error : 0f;
        }

        // Update hidden-to-output weights
        for (int o = 0; o < outputSize; o++)
        {
            for (int h = 0; h < hiddenSize; h++)
            {
                weightsHiddenOutput[o, h] -=
                    learningRate * outputDelta[o] * hidden[h];
            }

            biasOutput[o] -= learningRate * outputDelta[o];
        }

        // Update input-to-hidden weights
        for (int h = 0; h < hiddenSize; h++)
        {
            for (int i = 0; i < inputSize; i++)
            {
                weightsInputHidden[h, i] -=
                    learningRate * hiddenDelta[h] * inputs[i];
            }

            biasHidden[h] -= learningRate * hiddenDelta[h];
        }
    }

    // Predict the most likely movement
    public int Predict(float[] inputs)
    {
        float[] hidden;
        float[] probabilities = Forward(inputs, out hidden);

        int bestClass = 0;

        for (int i = 1; i < outputSize; i++)
        {
            if (probabilities[i] > probabilities[bestClass])
            {
                bestClass = i;
            }
        }

        return bestClass;
    }

    // Return all class probabilities
    public float[] PredictProbabilities(float[] inputs)
    {
        float[] hidden;
        return Forward(inputs, out hidden);
    }
}
