using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TetrisSpawner : MonoBehaviour
{
    public GameObject[] piezas;
    public Transform spawnPoint;

    private GameObject piezaActual;

    void Start()
    {
        SpawnPieza();
    }

    public void SpawnPieza()
    {
        int piezaIndex = Random.Range(0, piezas.Length);
        piezaActual = Instantiate(piezas[piezaIndex], spawnPoint.position, Quaternion.identity);

        RotarPiezaRandom();
    }

    private void RotarPiezaRandom()
    {
        int rotaciones = Random.Range(0, 4);
        piezaActual.transform.Rotate(0, 0, 90 * rotaciones);
    }
    public void RotarPieza()
    {
        if (piezaActual != null)
        {
            piezaActual.GetComponent<TetrisPiece>().RotarPieza();
        }
    }
    public void SoltarPieza()
    {
        if (piezaActual != null)
        {
            piezaActual.GetComponent<TetrisPiece>().SoltarPieza();
        }
    }
    public void MoverIzquierda()
    {
        if (piezaActual != null)
        {
            float moveAmount = piezaActual.GetComponent<TetrisPiece>().moveSpeed;
            piezaActual.transform.position += Vector3.left * moveAmount * 20f;
        }
    }
    public void MoverDerecha()
    {
        if (piezaActual != null)
        {
            float moveAmount = piezaActual.GetComponent<TetrisPiece>().moveSpeed;
            piezaActual.transform.position += Vector3.right * moveAmount * 20f;
        }
    }
}