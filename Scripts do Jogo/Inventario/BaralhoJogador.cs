using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class BaralhoJogador : MonoBehaviour
{
    //LISTAS EXCLUSIVAS PARA CARTAS CLONES
    public List<CartaDaCena> deckJogador = new List<CartaDaCena>();

    [SerializeField] UICard uiPrefab;
    [SerializeField] Transform uiParent;

    BancoCards bancoCartas;
    BancoDeAtaques bancoDeAtaques;

    public Canvas canvas;

    public DistribuiCartas distribuiCartas;

    public int numeroAleatorio;
    public Transform baralhoTransform;

    public void Start()
    {
        bancoDeAtaques = GetComponent<BancoDeAtaques>();
        distribuiCartas = GetComponent<DistribuiCartas>();
        bancoCartas = GetComponent<BancoCards>();
    }
    public void GeraTresCartasAleatorias()
    {
        StartCoroutine(CriaTresCartasParaOJogador());
    }
    private IEnumerator CriaTresCartasParaOJogador()
    {
        for (int i = 0; i < 3; i++)
        {
            yield return new WaitForSeconds(1f);

            NumeroAleatorio();
        }
    }
    public void NumeroAleatorio()
    {
        numeroAleatorio = UnityEngine.Random.Range(0, 6);

        CriaDuplicata();
    }
    public void CriaDuplicata()
    {
        CartaDaCena cartaClone = Instantiate(
            distribuiCartas.bancoDeCartasSelecionadasPeloJogador[numeroAleatorio],
           baralhoTransform,
           false

       );

        cartaClone.tag = "Carta Jogador";

        CartaRuntime cartaRuntime = new CartaRuntime();
        cartaRuntime.cartaOriginal = distribuiCartas.bancoDeCartasSelecionadasPeloJogador[numeroAleatorio].cartaBase; ; 
        cartaRuntime.Inicializar(bancoCartas.contaID);

        cartaClone.dados = cartaRuntime;

        cartaClone.GravaUI(cartaRuntime);
        cartaClone.PrintaDados(cartaRuntime);

        bancoCartas.geralCartaCenaLista.Add(cartaClone);
        bancoCartas.geralCartaRuntimeLista.Add(cartaRuntime);

        for (int i = 0; i < 2; i++)
        {
            bancoDeAtaques.contaAtaqueID++;

            cartaClone.listaAtaque[i].id = bancoDeAtaques.contaAtaqueID;

            bancoDeAtaques.geralAtaqueLista.Add(cartaClone.listaAtaque[i]);
            //Debug.Log("Ataque adicionado com sucesso !");
            //Debug.Log("ID do ataque : " + cartaClone.listaAtaque[i].id);
            //Debug.Log("Nome do ataque : " + cartaClone.listaAtaque[i].nome);
        }

        deckJogador.Add(cartaClone);

        cartaClone.transform.localPosition = Vector3.zero;

        bancoCartas.contaID++;
    }
}