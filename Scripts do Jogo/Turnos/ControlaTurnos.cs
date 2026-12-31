using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ControlaTurnos : MonoBehaviour
{
    public int tempoNocaute;
    public HudTelaTurno hudTelaTurno;
    public TurnoJogador turnoJogador;
    public TurnoOponente turnoOponente;
    public IA_Oponente iaOponente;
    public SistemaCombate sistemaDeCombate;
    public Cronometro cronometro;
    public FluxoDeJogo fluxoDeJogo;
    public InicioDeJogo inicioDeJogo;
    public AplicaEfeitosDoTurnoSeguinte aplicaEfeitosDoTurnoSeguinte;
    public BancoCards bancoCartas;
    public GameObject botaoPassaTurno;
    private int numeroTurno = 0;

    public TextMeshProUGUI textoTurno;

    public void Start()
    {
        //Para usar o GetComponent o Script deve estar no mesmo Objeto

        turnoJogador = GetComponent<TurnoJogador>();
        turnoOponente = GetComponent<TurnoOponente>();
        bancoCartas = FindFirstObjectByType<BancoCards>();
        hudTelaTurno = FindFirstObjectByType<HudTelaTurno>();
        aplicaEfeitosDoTurnoSeguinte = GetComponent<AplicaEfeitosDoTurnoSeguinte>();
        sistemaDeCombate = FindFirstObjectByType<SistemaCombate>();
        iaOponente = FindFirstObjectByType<IA_Oponente>();
        cronometro = GetComponent<Cronometro>();
        fluxoDeJogo = GetComponent<FluxoDeJogo>();
        inicioDeJogo = GetComponent <InicioDeJogo>();
    }
    public void RegistraNovoTurno()
    {
        numeroTurno++;
        AtualizaTextoTurno();

        Debug.Log($"Iniciando turno {numeroTurno}");
    }
    public void BotaoPassaOTurno()
    {
        Debug.Log("Passou o Turno");

        botaoPassaTurno.SetActive(false);

        sistemaDeCombate.travarJogador = true;

        Esperas();
    }
    public void Esperas()
    {
        //==========TURNO=OPONENTE==========//

        StartCoroutine(CasoOponenteComece());
    }
    

    public IEnumerator CasoOponenteComece()
    {
        yield return new WaitForSeconds(1f); // Impede erros

        turnoOponente.ChamaTurnoOponente();

        hudTelaTurno.AtivaDesativaTelaOponente();

        yield return new WaitForSeconds(2f);

        hudTelaTurno.AtivaDesativaTelaOponente();

        if (inicioDeJogo.GetDistribuiuCartasDoOponente() == false) // Caso o oponente não tenha começado, distribua suas cartas
        {
            fluxoDeJogo.PrimeirasTresCartasDoOponente();

            inicioDeJogo.SetDistribuiuCartasDoOponente(true);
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

        hudTelaTurno.AtivaDesativaTelaJogador();

        yield return new WaitForSeconds(2f);

        hudTelaTurno.AtivaDesativaTelaJogador();

        if (inicioDeJogo.GetDistribuiuCartasDoJogador() == false)
        {
            fluxoDeJogo.PrimeirasTresCartasDoJogador();

            inicioDeJogo.SetDistribuiuCartasDoJogador(true);
        }

        yield return new WaitForSeconds(3f);

        cronometro.ResetaCronometroJogador();
    }
    
    public void VerificaEfeitosDosAtaques() //Aplica os efeitos continuos ou de turno seguinte nas criaturas que estejam sob esses efeitos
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
