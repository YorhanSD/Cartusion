using System.Collections.Generic;
using UnityEngine;

public class BaralhoDeCartasDefensivasDoOponente : MonoBehaviour
{
    //LISTAS EXCLUSIVAS PARA CARTAS CLONES

    //public List<CartaDeDefesaDaCena> deckDeCartasDefensivasDoOponente = new List<CartaDeDefesaDaCena>();

    //[SerializeField] private List<CartaDaCena> cenaTemp = new List<CartaDaCena>();

    public List<CartaDeDefesaDaCena> bancoDeCartasSelecionadas = new List<CartaDeDefesaDaCena>();

    BaralhoOponente baralhoOponente;

    [SerializeField] UICard uiPrefab;
    [SerializeField] Transform uiParent;

    BancoCartasDefensivas bancoCartasDefensivas;
    IA_DefinePosicaoDasCartas ia_DefinePosicaoDasCartas;

    public Canvas canvas;
    public BancoCards bancoCartas;

    SalvaJogoPC salvaJogoPC;

    public int numeroAleatorio;
    public Transform baralhoTransform;

    public void Awake()
    {
        salvaJogoPC = GetComponent<SalvaJogoPC>();
    }

    public void Start()
    {
        ia_DefinePosicaoDasCartas = GetComponent<IA_DefinePosicaoDasCartas>();
        bancoCartasDefensivas = GetComponent<BancoCartasDefensivas>();
        baralhoOponente = GetComponent<BaralhoOponente>();

        FiltraCartas();
    }

    public void FiltraCartas()
    {
        //SalvaEscolhaPersonagem salvaEscolhaPersonagem = salvaJogoPC.PersonagemSalvo();

        for (int i = 0; i < 1; i++)
        {
            bancoDeCartasSelecionadas.Add(bancoCartasDefensivas.geralCartaDefesaLista[i]);
        }
    }
    public void CriaCartaDefensivaOponente()
    {
        ia_DefinePosicaoDasCartas.DefinePosicaoDaCartaDefensiva();
    }
    public void AdicionaCartaAosBancos(CartaDeDefesaDaCena cartaClone, CartaRuntime cartaRuntime)
    {
        //baralhoOponente.deckOponente.Add(cartaClone); // Adiciona a Carta de Defesa ao Deck Do Oponente

        //deckDeCartasDefensivasDoOponente.Add(cartaClone);

        bancoCartas.geralCartaCenaLista.Add(cartaClone); // Adiciona carta ao banco de cartas

        bancoCartas.geralCartaRuntimeLista.Add(cartaRuntime); // Adiciona carta ao banco de cartas runtime

        bancoCartas.contaID++;
    }
}
