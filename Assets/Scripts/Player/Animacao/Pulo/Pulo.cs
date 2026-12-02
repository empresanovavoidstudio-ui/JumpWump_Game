
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class Pulo : MonoBehaviour
{
    [Header("Configurações do Pulo")]
    public float alturaDoPulo = 2f;
    public float duracaoDoPulo = 0.5f;

    [Header("Input")]
    public InputAction puloAction;

    private Vector3 posicaoInicial;
    private bool estaPulando = false;

    private void Awake()
    {
        posicaoInicial = transform.localPosition;
    }

    private void OnEnable()
    {
        puloAction.Enable();
    }

    private void OnDisable()
    {
        puloAction.Disable();
    }

    private void Update()
    {
        if (puloAction.WasPressedThisFrame() && !estaPulando)
        {
            StartCoroutine(ExecutarPulo());
        }
    }

    private IEnumerator ExecutarPulo()
    {
        estaPulando = true;

        float tempo = 0f;

        while (tempo < duracaoDoPulo)
        {
            tempo += Time.deltaTime;

            float progresso = tempo / duracaoDoPulo;

            float altura = Mathf.Sin(progresso * Mathf.PI)
                           * alturaDoPulo;

            transform.localPosition =
                posicaoInicial + Vector3.up * altura;

            yield return null;
        }

        transform.localPosition = posicaoInicial;
        estaPulando = false;
    }
}
