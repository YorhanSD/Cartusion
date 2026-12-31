using System.Collections;
using UnityEngine;

public class InicioDeJogo : MonoBehaviour
{
    public FluxoDeJogo fluxoDeJogo;
    public ControlaTurnos controlaTurnos;
    int numeroSortiado;
    private bool jogadorComecouPrimeiro = false;
    private bool oponenteComecouPrimeiro = false;
    private bool distribuiuCartasDoJogador = false;
    private bool distribuiuCartasDoOponente = false;

    public void SetDistribuiuCartasDoOponente(bool _distribuiu)
    {
        distribuiuCartasDoOponente = _distribuiu;
    }
    public bool GetDistribuiuCartasDoOponente()
    {
        return distribuiuCartasDoOponente;
    }
    public void SetDistribuiuCartasDoJogador(bool _distribuiu)
    {
        distribuiuCartasDoJogador = _distribuiu;
    }
    public bool GetDistribuiuCartasDoJogador()
    {
        return distribuiuCartasDoJogador;
    }
    public void SetJogadorComecou(bool _jogador)
    {
        jogadorComecouPrimeiro = _jogador;
    }
    public bool GetJogadorComecou()
    {
        return jogadorComecouPrimeiro;
    }
    public void SetOponenteComecou(bool _oponente)
    {
        oponenteComecouPrimeiro = _oponente;
    }
    public bool GetOponenteComecou()
    {
        return oponenteComecouPrimeiro;
    }

    void Start()
    {
        fluxoDeJogo = GetComponent<FluxoDeJogo>();

        controlaTurnos = GetComponent<ControlaTurnos>();

        NumeroAleatorio();
    }
    public void NumeroAleatorio()
    {
        numeroSortiado = Random.Range(0, 2);

        Debug.Log($"Número Sortiado : {numeroSortiado}");

        // 0 começa jogador
        // 1 começa oponente

        if(numeroSortiado == 0)
        {
            JogadorComeca();

            Debug.Log("Jogador Começou");
        }
        else
        {
            OponenteComeca();

            Debug.Log("Oponente Começou");
        }
    }

    public void JogadorComeca()
    {
        controlaTurnos.RegistraNovoTurno();

        SetJogadorComecou(true);

        SetOponenteComecou(false);

        fluxoDeJogo.PrimeirasTresCartasDoJogador();

        SetDistribuiuCartasDoOponente(false);

        SetDistribuiuCartasDoJogador(true);
    }

    public void OponenteComeca()
    {
        SetOponenteComecou(true);

        SetJogadorComecou(false);

        fluxoDeJogo.PrimeirasTresCartasDoOponente();

        SetDistribuiuCartasDoOponente(true);

        SetDistribuiuCartasDoJogador(false);

        controlaTurnos.Esperas();
    }
}
