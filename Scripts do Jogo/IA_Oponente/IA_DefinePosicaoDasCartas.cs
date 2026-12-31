using System.Collections;
using System.Collections.Generic; //Serve para usar listas
using UnityEngine;
using UnityEngine.UI;

public class IA_DefinePosicaoDasCartas : MonoBehaviour
{
    public DistribuiCartas distribuiCartas;

    public BaralhoOponente baralhoOponente;

    public BaralhoDeCartasDefensivasDoOponente baralhoDeCartasDefensivas;

    public List<Casa> casesOponente = new List<Casa>();

    public Casa casaVazia;

    public BancoCards bancoCards;

    public IA_EscolheAtaque ia_EscolheAtaque;

    public void Start()
    {
        baralhoOponente = GetComponent<BaralhoOponente>();
        distribuiCartas = GetComponent<DistribuiCartas>();
        baralhoDeCartasDefensivas = GetComponent<BaralhoDeCartasDefensivasDoOponente>();
        bancoCards = GetComponent<BancoCards>();
        ia_EscolheAtaque = GetComponent<IA_EscolheAtaque>();
    }

    public void IniciarDefinirPosicoes()
    {
        StartCoroutine(DefinirPosicaoDasTresCartasIniciais());
    }
    private IEnumerator DefinirPosicaoDasTresCartasIniciais()
    {
        for(int i = 0; i < 3; i++)
        {
            yield return new WaitForSeconds(1f);

            if (!AchaCasasVazias())
            {
                Debug.Log("Não existem casas disponíveis para distribuir as cartas.");
                yield break;
            }

            baralhoOponente.SorteiaNumeroAleatorio();

            CartaDaCena cartaClone = Instantiate(distribuiCartas.bancoDeCartasSelecionadasPeloOponente[baralhoOponente.numeroAleatorio], casaVazia.transform, false);

            cartaClone.tag = "Carta Oponente";

            cartaClone.fundoCarta.color = new Color32(220, 20, 60, 255); //Crimson

            cartaClone.estado.SetEstaAtivada(true);

            cartaClone.GetComponent<MoveCarta>().enabled = false; //Desativa Mover Carta

            baralhoOponente.CriaDuplicata(cartaClone);
        }
    }
    public void DefinePosicaoDaCartaDefensiva()
    {
        if (!AchaCasasVazias()) //Procura por cartas vazias
        {
            Debug.Log("Não existem casas disponíveis para a carta defensiva.");
            return;
        }

        CartaDeDefesaDaCena _cartaClone = Instantiate(baralhoDeCartasDefensivas.bancoDeCartasSelecionadas[0], casaVazia.transform, false);

        CartaRuntime cartaRuntime = new CartaRuntime();
        cartaRuntime.cartaOriginal = baralhoDeCartasDefensivas.bancoDeCartasSelecionadas[0].cartaBase; ;
        cartaRuntime.Inicializar(bancoCards.contaID);

        _cartaClone.dados = cartaRuntime;

        _cartaClone.GravaUI(cartaRuntime);

        _cartaClone.PrintaDados(cartaRuntime);

        _cartaClone.tag = "Carta Oponente";

        _cartaClone.estado.SetEstaAtivada(true);

        _cartaClone.GetComponent<MoveCarta>().enabled = false;

        _cartaClone.transform.localPosition = Vector3.zero; // Faz com que o objeto clone sejá instanciado no local correto

        ia_EscolheAtaque.SetEscolheAtaqueDaCartaDefensiva(_cartaClone);

        baralhoDeCartasDefensivas.AdicionaCartaAosBancos(_cartaClone, cartaRuntime);
    }
    public void DefinePosicaoUmaCarta()
    {
        if (!AchaCasasVazias()) // Procura por casas vazias
        {
            Debug.Log("Não existem casas disponíveis para criar uma carta.");
            return;
        }

        baralhoOponente.SorteiaNumeroAleatorio();

        CartaDaCena cartaClone = Instantiate(distribuiCartas.bancoDeCartasSelecionadasPeloOponente[baralhoOponente.numeroAleatorio], casaVazia.transform, false);

        cartaClone.tag = "Carta Oponente";

        cartaClone.estado.SetEstaAtivada(true);

        cartaClone.GetComponent<MoveCarta>().enabled = false; //Desativa Mover Carta

        baralhoOponente.CriaDuplicata(cartaClone);
    }
    public bool AchaCasasVazias()
    {
        for (int i = casesOponente.Count - 1; i >= 0; i--)
        {
            Casa _casaEscolhida = casesOponente[i];

            if (_casaEscolhida == null)
                continue;

            if (_casaEscolhida.GetCaseOcupadoJogador() ||
                _casaEscolhida.GetCaseOcupadoOponente())
            {
                continue;
            }

            casaVazia = _casaEscolhida;

            return true;
        }

        return false;
    }
}
