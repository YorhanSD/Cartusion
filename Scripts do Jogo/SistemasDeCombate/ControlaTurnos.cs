using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ControlaTurnos : MonoBehaviour
{
    //public bool turnoOponente;
    public int tempoNocaute;
    TurnoJogador turnoJogador;
    TurnoOponente turnoOponente;
    IA_Oponente iaOponente;
    SistemaCombate sistemaDeCombate;
    Cronometro cronometro;
    FluxoDeJogo fluxoDeJogo;
    InicioDeJogo inicioDeJogo;
    IA_DefinePosicaoDasCartas ia_DefinePosicaoDasCartas;
    BaralhoJogador baralhoJogador;
    BaralhoOponente baralhoOponente;
    IA_MapeamentoDeCases ia_MapeamentoDeCases;
    AplicaEfeitosDoTurnoSeguinte aplicaEfeitosDoTurnoSeguinte;

    public BancoCards bancoCartas;
    public GameObject telaTurnoJogador;
    public GameObject telaTurnoOponente;
    public GameObject botaoPassaTurno;
    private int numeroTurno;
    private bool ativaTelaJogador;
    private bool ativaTelaOponente;

    public TextMeshProUGUI textoTurno;

    public void Start()
    {
        numeroTurno = 1;

        //Para usar o GetComponent o Script deve estar no mesmo Objeto

        turnoJogador = GetComponent<TurnoJogador>();
        turnoOponente = GetComponent<TurnoOponente>();
        bancoCartas = GetComponent<BancoCards>();
        aplicaEfeitosDoTurnoSeguinte = GetComponent<AplicaEfeitosDoTurnoSeguinte>();
        sistemaDeCombate = GetComponent<SistemaCombate>();
        iaOponente = GetComponent<IA_Oponente>();
        cronometro = GetComponent<Cronometro>();
        baralhoJogador = GetComponent<BaralhoJogador>();
        baralhoOponente = GetComponent<BaralhoOponente>();
        ia_MapeamentoDeCases = GetComponent<IA_MapeamentoDeCases>();
        fluxoDeJogo = GetComponent<FluxoDeJogo>();
        inicioDeJogo = GetComponent <InicioDeJogo>();
        ia_DefinePosicaoDasCartas = GetComponent<IA_DefinePosicaoDasCartas>();
    }

    public void BotaoPassaOTurno()
    {
        Debug.Log("Passou o Turno");

        /*
        if (inicioDeJogo.GetJogadorComecou())
        {
            numeroTurno = 2;
        }

        if (inicioDeJogo.GetOponenteComecou())
        {
            numeroTurno = 3;
        }
        */

        botaoPassaTurno.SetActive(false);

        sistemaDeCombate.travarJogador = true;

        Esperas();
    }
    public void Esperas()
    {
        //baralhoOponente.casaReferenciaDeMaiorPosicao = 15;

        //==========TURNO=OPONENTE==========//

        StartCoroutine(CasoOponenteComece());
    }
    public void AtivaDesativaTelaOponente()
    {
        ativaTelaOponente = !ativaTelaOponente;
        telaTurnoOponente.SetActive(ativaTelaOponente);
    }
    public void AtivaDesativaTelaJogador()
    {
        ativaTelaJogador = !ativaTelaJogador;
        telaTurnoJogador.SetActive(ativaTelaJogador);
    }

    public IEnumerator CasoOponenteComece()
    {
        yield return new WaitForSeconds(1f); // Impede erros

        turnoOponente.ChamaTurnoOponente();

        AtivaDesativaTelaOponente();

        yield return new WaitForSeconds(2f);

        AtivaDesativaTelaOponente();

        if (inicioDeJogo.GetDistribuiuCartasDoOponente() == false) // Caso o oponente não tenha começado, distribua suas cartas
        {
            fluxoDeJogo.PrimeirasTresCartasDoOponente();

            inicioDeJogo.SetDistribuiuCartasDoOponente(true);

            inicioDeJogo.SetOponenteComecou(false);
        }
        else // Quando ele não começa a partida, ou já não é o primeiro turno, ele pode mover as suas cartas
        {
            iaOponente.ControleDeAcoes();
        }

        cronometro.ResetaCronometroOponente();

        yield return new WaitForSeconds(3f);

        turnoOponente.SetTurnoOponente(false);

        //==========TURNO=JOGADOR==========//

        StartCoroutine(CasoJogadorComece());
    }

    public IEnumerator CasoJogadorComece()
    {
        yield return new WaitForSeconds(1f); // Impede erros

        turnoJogador.ChamaTurnoJogador();

        AtivaDesativaTelaJogador();

        yield return new WaitForSeconds(2f);

        AtivaDesativaTelaJogador();

        if (inicioDeJogo.GetDistribuiuCartasDoJogador() == false)
        {
            fluxoDeJogo.PrimeirasTresCartasDoJogador();

            inicioDeJogo.SetDistribuiuCartasDoJogador(true);

            inicioDeJogo.SetJogadorComecou(false);
        }

        yield return new WaitForSeconds(3f);

        cronometro.ResetaCronometroJogador();
    }
    
    public void VerificaEfeitosDosAtaques()
    {
        aplicaEfeitosDoTurnoSeguinte.AplicaNocaute();
        aplicaEfeitosDoTurnoSeguinte.AplicaVirose();
        aplicaEfeitosDoTurnoSeguinte.AplicaQueimadura();
        aplicaEfeitosDoTurnoSeguinte.AplicaSangramento();
    }
    public void AtualizaTextoTurno()
    {
        textoTurno.text = numeroTurno.ToString();
    }
    public int GetTurnoAtual()
    {
        return numeroTurno;
    }
    public void AtualizaNumeroTurno(int _numero)
    {
        numeroTurno += _numero;
    }
}
