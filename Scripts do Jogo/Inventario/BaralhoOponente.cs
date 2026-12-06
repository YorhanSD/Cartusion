using System.Collections.Generic;
using UnityEngine;

public class BaralhoOponente : MonoBehaviour
{
    //LISTAS EXCLUSIVAS PARA CARTAS CLONES
    public List<CartaDaCena> deckOponente = new List<CartaDaCena>();

    //[SerializeField] private List<CartaOriginal> dadosTemp = new List<CartaOriginal>();

    [SerializeField] UICard uiPrefab;
    [SerializeField] Transform uiParent;

    public IA_EscolheAtaque ia_escolheAtaque;
    public IA_DefinePosicaoDasCartas ia_DefinePosicaoDasCartas;

    public DistribuiCartas distribuiCartas;

    public SalvaJogoPC salvaJogoPC;
    public BancoCards bancoCartas;
    public BancoDeAtaques bancoDeAtaques;

    public Canvas canvas;
    public int numeroAleatorio;
    //public int casaReferenciaDeMaiorPosicao = 15;
    public Transform casaTransform;

    public void Awake()
    {
        ia_escolheAtaque = GetComponent<IA_EscolheAtaque>();
        ia_DefinePosicaoDasCartas = GetComponent<IA_DefinePosicaoDasCartas>();

        distribuiCartas = GetComponent<DistribuiCartas>();

        salvaJogoPC = GetComponent<SalvaJogoPC>();
        bancoCartas = GetComponent<BancoCards>();
        bancoDeAtaques = GetComponent<BancoDeAtaques>();
    }
    public void GeraTresCartasAleatorias()
    {
        ia_DefinePosicaoDasCartas.IniciarDefinirPosicoes();
    }
    public void GeraUmaCarta()
    {
        ia_DefinePosicaoDasCartas.DefinePosicaoUmaCarta();
    }
    public void SorteiaNumeroAleatorio()
    {
        numeroAleatorio = Random.Range(0, 6);
    }
    public void CriaDuplicata(CartaDaCena cartaClone)
    {
        CartaRuntime cartaRuntime = new CartaRuntime();
        cartaRuntime.cartaOriginal = distribuiCartas.bancoDeCartasSelecionadasPeloOponente[numeroAleatorio].cartaBase; ;
        cartaRuntime.Inicializar(bancoCartas.contaID);

        cartaClone.dados = cartaRuntime;

        cartaClone.GravaUI(cartaRuntime);
        cartaClone.PrintaDados(cartaRuntime);

        bancoCartas.geralCartaCenaLista.Add(cartaClone);
        bancoCartas.geralCartaRuntimeLista.Add(cartaRuntime);
        deckOponente.Add(cartaClone);

        for (int i = 0; i < 2; i++)
        {
            bancoDeAtaques.geralAtaqueLista.Add(cartaClone.listaAtaque[i]);
            //Debug.Log("Ataque adicionado com sucesso !");
            //Debug.Log("ID do ataque : " + cartaClone.listaAtaque[i].id);
            //Debug.Log("Nome do ataque : " + cartaClone.listaAtaque[i].nome);
        }

        cartaClone.transform.localPosition = Vector3.zero;

        ia_escolheAtaque.SetEscolheAtaqueDaCarta(cartaClone);

        bancoCartas.contaID++;
    }

}

