using UnityEngine;

public class TurnoJogador : MonoBehaviour
{
    private bool turnoJogador;
    public InicioDeJogo inicioDeJogo;
    public TurnoResetaCartas turnoResetaCartas;
    public SistemaCombate sistemaDeCombate;
    public ControlaTurnos controlaTurno;
    public FluxoDeJogo fluxoDeJogo;
    
    void Start()
    {
        inicioDeJogo = GetComponent<InicioDeJogo>();
        turnoResetaCartas = GetComponent<TurnoResetaCartas>();
        sistemaDeCombate = GetComponent<SistemaCombate>();
        controlaTurno = GetComponent<ControlaTurnos>();
        fluxoDeJogo = GetComponent<FluxoDeJogo>();
    }
    public void SetTurnoJogador(bool _eTurnoJogador)
    {
        turnoJogador = _eTurnoJogador;
    }
    public bool GetTurnoJogador()
    {
        return turnoJogador;
    }
    public void ChamaTurnoJogador()
    {
        Debug.Log("Turno do Oponente");

        controlaTurno.AtualizaNumeroTurno(1);
        controlaTurno.AtualizaTextoTurno();

        if (inicioDeJogo.GetJogadorComecou() == false && inicioDeJogo.GetOponenteComecou() == false) // Impede que o jogador compre outra carta no turno em que ele começar
        {
            fluxoDeJogo.ControleDeFluxoJogador();
        }

        sistemaDeCombate.travarJogador = false;

        controlaTurno.botaoPassaTurno.SetActive(true);

        Cursor.visible = true;

        turnoResetaCartas.ResetaMovimentoDasCartas();

        turnoResetaCartas.TiraOsEfeitosDosAtaques();

        controlaTurno.VerificaEfeitosDosAtaques();

        controlaTurno.AtualizaTextoTurno();
    }
}
