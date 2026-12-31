using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Cronometro : MonoBehaviour
{
    public Regras_Jogo regrasJogo;
    public float tempoJogador;
    public TextMeshProUGUI tempoTextoJogador;
    public float tempoOponente;
    public TextMeshProUGUI tempoTextoOponente;

    private Coroutine cronometroJogador;
    private Coroutine cronometroOponente;

    void Start()
    {
        // "FindFirstObjectByType" serve apenas para scripts unicos em cena
        regrasJogo = FindFirstObjectByType<Regras_Jogo>();

        tempoJogador = 120;
        tempoOponente = 120;

        IniciaCronometro_Jogador();
    }

    public void ResetaCronometroJogador()
    {
        tempoJogador = 120;

        ParaCronometro_Oponente();
        IniciaCronometro_Jogador();
    }

    public void ResetaCronometroOponente()
    {
        tempoOponente = 120;
        ParaCronometro_Jogador();
        IniciaCronometro_Oponente();
    }

    public void IniciaCronometro_Jogador()
    {
        if (cronometroJogador == null)
        {
            cronometroJogador = StartCoroutine(TemporizadorJogador());
        }
    }
    public void ParaCronometro_Jogador()
    {
        if (cronometroJogador != null)
        {
            StopCoroutine(cronometroJogador);
            cronometroJogador = null;
        }
    }
    public void IniciaCronometro_Oponente()
    {
        if (cronometroOponente == null)
        {
            cronometroOponente = StartCoroutine(TemporizadorOponente());
        }
    }
    public void ParaCronometro_Oponente()
    {
        if (cronometroOponente != null)
        {
            StopCoroutine(cronometroOponente);
            cronometroOponente = null;
        }
    }

    public IEnumerator TemporizadorJogador()
    {
        while (tempoJogador > 0)
        {
            yield return new WaitForSeconds(1f);
            tempoTextoJogador.text = tempoJogador.ToString();
            tempoJogador--;
        }

        JogadorEstorouOTempo();
    }

    public IEnumerator TemporizadorOponente()
    {
        while (tempoOponente > 0)
        {
            yield return new WaitForSeconds(1f);
            tempoTextoOponente.text = tempoOponente.ToString();
            tempoOponente--;
        }
    }

    public void JogadorEstorouOTempo() // Se o jogador estourar o tempo, ele perde
    {
        regrasJogo.PerdeuPorFaltaDeTempo();
        regrasJogo.ChamaTelaDeDerrota();
    }
}
