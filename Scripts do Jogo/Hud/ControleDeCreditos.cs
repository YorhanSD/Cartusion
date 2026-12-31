using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ControleDeCreditos : MonoBehaviour
{
    public int creditosDoJogador;
    public int creditosDoOponente;
    public TextMeshProUGUI textoCreditosDoOponente;
    public TextMeshProUGUI textoCreditosDoJogador;

    void Start()
    {
        AdicionaCreditosAoJogador(500);
        AdicionaCreditosAoOponente(500);
    }
    public void AdicionaCreditosAoJogador(int _creditos)
    {
        creditosDoJogador += _creditos;

        textoCreditosDoJogador.text = creditosDoJogador.ToString();
    }
    public void AdicionaCreditosAoOponente(int _creditos)
    {
        creditosDoOponente += _creditos;

        textoCreditosDoOponente.text = creditosDoOponente.ToString();
    }
    public void VerificaSeECartaDoJogadorOUOponente(CartaDaCena _carta)
    {
        if(_carta.gameObject.tag == "Carta Jogador")
        {
            AdicionaCreditosAoOponente(2000);
        }
        else if (_carta.gameObject.tag == "Carta Oponente")
        {
            AdicionaCreditosAoJogador(2000);
        }
        else
        {
            Debug.Log("ERRO: Carta não possui tag definida !");
        }
    }
}
