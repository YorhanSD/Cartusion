using System.Collections.Generic;
using UnityEngine;

public class BaralhoDeCartasConsumiveisDoOponente : MonoBehaviour
{
    //LISTAS EXCLUSIVAS PARA CARTAS CLONES
    public List<CartaDinamicaDaCena> deckOponenteCartasConsumiveis = new List<CartaDinamicaDaCena>();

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
        SalvaOponente salvaOponente = salvaJogoPC.OponenteSalvo();

        for (int i = 0; i < 4; i++)
        {
            if (bancoCartasDinamicas.geralCartaDinamicaLista[i].GetIDCartaDinamica() == salvaOponente.GetPrimeiraCarta())
            {
                bancoDeCartasSelecionadas.Add(bancoCartasDinamicas.geralCartaDinamicaLista[i]);
            }

            if (bancoCartasDinamicas.geralCartaDinamicaLista[i].GetIDCartaDinamica() == salvaOponente.GetSegundaCarta())
            {
                bancoDeCartasSelecionadas.Add(bancoCartasDinamicas.geralCartaDinamicaLista[i]);
            }

            if (bancoCartasDinamicas.geralCartaDinamicaLista[i].GetIDCartaDinamica() == salvaOponente.GetTerceiraCarta())
            {
                bancoDeCartasSelecionadas.Add(bancoCartasDinamicas.geralCartaDinamicaLista[i]);
            }

            if (bancoCartasDinamicas.geralCartaDinamicaLista[i].GetIDCartaDinamica() == salvaOponente.GetQuartaCarta())
            {
                bancoDeCartasSelecionadas.Add(bancoCartasDinamicas.geralCartaDinamicaLista[i]);
            }
        }
    }
    public void CriaProximaCartaConsumivelOponente()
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

        deckOponenteCartasConsumiveis.Add(cartaClone);

        cartaClone.transform.localPosition = Vector3.zero;

        bancoCartasDinamicas.contaID++;

        cartaClone.SetIDCartaDinamica(bancoCartasDinamicas.contaID);
    }
}
