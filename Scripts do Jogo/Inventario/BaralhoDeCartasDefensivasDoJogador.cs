using System.Collections.Generic;
using UnityEngine;

public class BaralhoDeCartasDefensivasDoJogador : MonoBehaviour
{
    //LISTAS EXCLUSIVAS PARA CARTAS CLONES

    [SerializeField] private List<CartaDeDefesaDaCena> bancoDeCartasSelecionadas = new List<CartaDeDefesaDaCena>();

    //public List<CartaDeDefesaDaCena> deckDeCartasDefensivasDoJogador = new List<CartaDeDefesaDaCena>();

    [SerializeField] UICard uiPrefab;
    [SerializeField] Transform uiParent;

    public BaralhoJogador baralhoJogador;
    public BancoCartasDefensivas bancoCartasDefensivas;
    public SalvaJogoPC salvaJogoPC;

    public Canvas canvas;
    public BancoCards bancoCartas;

    public int numeroAleatorio;
    public Transform baralhoTransform;

    public void Awake()
    {
        salvaJogoPC = GetComponent<SalvaJogoPC>();
        bancoCartasDefensivas = GetComponent<BancoCartasDefensivas>();

        FiltraCartas();
    }

    public void FiltraCartas()
    {
        //SalvaEscolhaPersonagem salvaEscolhaPersonagem = salvaJogoPC.PersonagemSalvo();

        for (int i = 0; i < 1; i++)
        {
            //if (bancoCartasDefensivas.geralCartaDefesaLista[i].dados.ID == salvaEscolhaPersonagem.GetPrimeiraCarta())
            //{
                bancoDeCartasSelecionadas.Add(bancoCartasDefensivas.geralCartaDefesaLista[i]);
            //}
        }

        //NumeroAleatorio();
    }
    public void CriaCartaDefensivaJogador()
    {
        CriaDuplicata();
        //NumeroAleatorio();
    }
    public void NumeroAleatorio()
    {
        //numeroAleatorio = UnityEngine.Random.Range(0, 1);

        //CriaDuplicata();
    }
    public void CriaDuplicata()
    {
        CartaDeDefesaDaCena cartaClone = Instantiate(
            bancoDeCartasSelecionadas[0],
           baralhoTransform,
           false
       );

        CartaRuntime cartaRuntime = new CartaRuntime();
        cartaRuntime.cartaOriginal = bancoDeCartasSelecionadas[0].cartaBase; 
        cartaRuntime.Inicializar(bancoCartas.contaID);

        cartaClone.dados = cartaRuntime;

        cartaClone.GravaUI(cartaRuntime);

        cartaClone.PrintaDados(cartaRuntime);

        AdicionaCartaAosBancos(cartaClone, cartaRuntime);

        cartaClone.dados.especieSelecionada = "Neutro";

        cartaClone.transform.localPosition = Vector3.zero;
    }

    public void AdicionaCartaAosBancos(CartaDeDefesaDaCena cartaClone, CartaRuntime cartaRuntime) // Não adicionar a carta defensiva no baralho de cartas defensivas !
    {
        //baralhoJogador.deckJogador.Add(cartaClone); // Adiciona carta defensiva ao deck do jogador

        //deckDeCartasDefensivasDoJogador.Add(cartaClone);

        bancoCartas.geralCartaCenaLista.Add(cartaClone); // Adiciona carta ao banco de cartas

        bancoCartas.geralCartaRuntimeLista.Add(cartaRuntime); // Adiciona carta ao banco de cartas runtime

        bancoCartas.contaID++;
    }
}
