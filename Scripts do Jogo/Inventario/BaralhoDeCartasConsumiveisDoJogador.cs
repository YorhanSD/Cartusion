using System.Collections.Generic;
using UnityEngine;

public class BaralhoDeCartasConsumiveisDoJogador : MonoBehaviour
{
    //LISTAS EXCLUSIVAS PARA CARTAS CLONES
    public List<CartaDinamicaDaCena> deckJogadorCartasConsumiveis = new List<CartaDinamicaDaCena>();

    //[SerializeField] private List<CartaDaCena> cenaTemp = new List<CartaDaCena>();
    [SerializeField] private List<CartaDinamicaDaCena> bancoDeCartasSelecionadas = new List<CartaDinamicaDaCena>();


    [SerializeField] UICard uiPrefab;
    [SerializeField] Transform uiParent;

    BancoCartasDinamicas bancoCartasDinamicas;

    public Canvas canvas;

    SalvaJogoPC salvaJogoPC;

    public int numeroAleatorio;
    public Transform baralhoTransform;

    public void Awake()
    {
        salvaJogoPC = GetComponent<SalvaJogoPC>();
        bancoCartasDinamicas = GetComponent<BancoCartasDinamicas>();
        FiltraCartas();
    }

    public void FiltraCartas()
    {
        SalvaEscolhaPersonagem salvaEscolhaPersonagem = salvaJogoPC.PersonagemSalvo();

        for (int i = 0; i < 4; i++)
        {
            if (bancoCartasDinamicas.geralCartaDinamicaLista[i].GetIDCartaDinamica() == salvaEscolhaPersonagem.GetPrimeiraCarta())
            {
                bancoDeCartasSelecionadas.Add(bancoCartasDinamicas.geralCartaDinamicaLista[i]);
            }

            if (bancoCartasDinamicas.geralCartaDinamicaLista[i].GetIDCartaDinamica() == salvaEscolhaPersonagem.GetSegundaCarta())
            {
                bancoDeCartasSelecionadas.Add(bancoCartasDinamicas.geralCartaDinamicaLista[i]);
            }

            if (bancoCartasDinamicas.geralCartaDinamicaLista[i].GetIDCartaDinamica() == salvaEscolhaPersonagem.GetTerceiraCarta())
            {
                bancoDeCartasSelecionadas.Add(bancoCartasDinamicas.geralCartaDinamicaLista[i]);
            }

            if (bancoCartasDinamicas.geralCartaDinamicaLista[i].GetIDCartaDinamica() == salvaEscolhaPersonagem.GetQuartaCarta())
            {
                bancoDeCartasSelecionadas.Add(bancoCartasDinamicas.geralCartaDinamicaLista[i]);
            }
        }
    }
    public void CriaProximaCartaConsumivelJogador()
    {
        NumeroAleatorio();
    }
    public void NumeroAleatorio()
    {
        numeroAleatorio = UnityEngine.Random.Range(0, 4);

        CriaDuplicata();
    }
    public void CriaDuplicata()
    {
        CartaDinamicaDaCena cartaClone = Instantiate(
            bancoDeCartasSelecionadas[numeroAleatorio],
           baralhoTransform,
           false

       );

        bancoCartasDinamicas.geralCartaDinamicaLista.Add(cartaClone);

        deckJogadorCartasConsumiveis.Add(cartaClone);

        cartaClone.transform.localPosition = Vector3.zero;

        bancoCartasDinamicas.contaID++;

        cartaClone.SetIDCartaDinamica(bancoCartasDinamicas.contaID);
    }
}
