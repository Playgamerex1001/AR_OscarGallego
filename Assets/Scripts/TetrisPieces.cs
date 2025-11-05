using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class TetrisPiece : MonoBehaviour
{
    [Header("Velocidades")]
    public float fallSpeed = 1.0f;
    public float moveSpeed = 0.5f;

    private bool isFalling = true;
    private bool touchLimit = false;

    private List<Collider> detectedColliders = new List<Collider>();
    void Update()
    {
        if (isFalling)
        {
            transform.position += Vector3.down * fallSpeed * Time.deltaTime;
        }
    }

    public void RotarPieza()
    {
        transform.Rotate(0, 0, 90);  // Rota la pieza 90 grados
    }

    public void SoltarPieza()
    {
        StartCoroutine(SoltarRapido());
    }

    private System.Collections.IEnumerator SoltarRapido()
    {
        float originalSpeed = fallSpeed;
        fallSpeed *= 10f;
        yield return new WaitForSeconds(0.5f);
        fallSpeed = originalSpeed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Si toca el suelo o un bloque, deja de caer
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Block"))
        {
            if (isFalling)
            {
                isFalling = false;

                // Detectar bloques cercanos
                DetectarCollidersAdyacentes();
                Debug.Log(detectedColliders.Count);

                if (detectedColliders.Count >= 6)
                {
                    DestruirColliders();
                }

                // Spawnear nueva pieza
                FindObjectOfType<TetrisSpawner>().SpawnPieza(); // Spawnea una nueva pieza
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isFalling && other.CompareTag("Limit"))
        {
            touchLimit = true;
            Debug.Log("Límite superior alcanzado (trigger).");

            PausarJuego();
        }
    }
    private void PausarJuego()
    {
        Time.timeScale = 0f;
        Debug.Log("¡Juego detenido! El límite superior ha sido alcanzado.");
    }

    private void DetectarCollidersAdyacentes()
    {
        Vector3[] checkPositions = {
            transform.position + Vector3.left * 1f,
            transform.position + Vector3.right * 1f,
        };

        foreach (Vector3 position in checkPositions)
        {
            RaycastHit hit;
            if (Physics.Raycast(position, Vector3.down, out hit, 1.0f))
            {
                if (hit.collider.CompareTag("Block"))
                {
                    detectedColliders.Add(hit.collider);
                }
            }
        }
    }

    private void DestruirColliders()
    {
        foreach (Collider col in detectedColliders)
        {
            Destroy(col.gameObject);
        }
        detectedColliders.Clear();
    }
}