using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public enum States
{
    CanMove,
    CantMove
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public BoxCollider2D collider;
    public GameObject token1, token2;
    public int Size = 3;
    public int[,] Matrix;
    [SerializeField] private States state = States.CanMove;
    public Camera camera;

    void Start()
    {
        Instance = this;
        Matrix = new int[Size, Size];
        Calculs.CalculateDistances(collider, Size);
        for (int i = 0; i < Size; i++)
        {
            for (int j = 0; j < Size; j++)
            {
                Matrix[i, j] = 0; // 0: desocupat, 1: fitxa jugador 1, -1: fitxa IA;
            }
        }
    }

    private void Update()
    {
        if (state == States.CanMove)
        {
            if (Mouse.current == null) return;

            Vector3 m = Mouse.current.position.ReadValue();
            m.z = 10f;
            Vector3 mousepos = camera.ScreenToWorldPoint(m);

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                if (Calculs.CheckIfValidClick((Vector2)mousepos, Matrix))
                {
                    state = States.CantMove;
                    if (Calculs.EvaluateWin(Matrix) == 2)
                        StartCoroutine(WaitingABit());
                }
            }
        }
    }

    private IEnumerator WaitingABit()
    {
        yield return new WaitForSeconds(0.5f); 
        PlayMinimaxAI(); 
    }

    // --- LÓGICA MINIMAX ---

    public void PlayMinimaxAI()
    {
        int bestScore = int.MaxValue;
        int moveX = -1;
        int moveY = -1;

        // La IA es el equipo -1, por lo que su objetivo es MINIMIZAR la puntuación.
        for (int i = 0; i < Size; i++)
        {
            for (int j = 0; j < Size; j++)
            {
                if (Matrix[i, j] == 0) 
                {
                    Matrix[i, j] = -1; // Hacemos el movimiento de la IA
                    int score = Minimax(Matrix, 0, true); // Calculamos su valor futuro
                    Matrix[i, j] = 0; // DESHACEMOS el movimiento (Backtracking)

                    if (score < bestScore) // Si es mejor (más bajo) que el anterior
                    {
                        bestScore = score;
                        moveX = i;
                        moveY = j;
                    }
                }
            }
        }

        DoMove(moveX, moveY, -1);

        if (Calculs.EvaluateWin(Matrix) == 2)
        {
            state = States.CanMove;
        }
    }

    private int Minimax(int[,] board, int depth, bool isMaximizing)
    {
        int result = Calculs.EvaluateWin(board);

        // Evaluamos el estado del tablero
        // Restamos o sumamos "depth" para que la IA prefiera ganar rápido o retrasar su derrota.
        if (result == 1) return 10 - depth;   // Gana el Jugador 
        if (result == -1) return -10 + depth; // Gana la IA 
        if (result == 0) return 0;            // Empate

        if (isMaximizing) // Turno simulado del Jugador (busca la puntuación más ALTA)
        {
            int bestScore = int.MinValue;
            for (int i = 0; i < Size; i++)
            {
                for (int j = 0; j < Size; j++)
                {
                    if (board[i, j] == 0)
                    {
                        board[i, j] = 1;
                        int score = Minimax(board, depth + 1, false);
                        board[i, j] = 0;
                        bestScore = Mathf.Max(score, bestScore);
                    }
                }
            }
            return bestScore;
        }
        else // Turno simulado de la IA (busca la puntuación más BAJA)
        {
            int bestScore = int.MaxValue;
            for (int i = 0; i < Size; i++)
            {
                for (int j = 0; j < Size; j++)
                {
                    if (board[i, j] == 0)
                    {
                        board[i, j] = -1;
                        int score = Minimax(board, depth + 1, true);
                        board[i, j] = 0;
                        bestScore = Mathf.Min(score, bestScore);
                    }
                }
            }
            return bestScore;
        }
    }

    public void DoMove(int x, int y, int team)
    {
        Matrix[x, y] = team;

        if (team == 1)
            Instantiate(token1, Calculs.CalculatePoint(x, y), Quaternion.identity);
        else
            Instantiate(token2, Calculs.CalculatePoint(x, y), Quaternion.identity);

        int result = Calculs.EvaluateWin(Matrix);
        switch (result)
        {
            case 0:
                Debug.Log("Draw");
                break;
            case 1:
                Debug.Log("You Win");
                break;
            case -1:
                Debug.Log("You Lose");
                break;
            case 2:
                break;
        }
    }
}