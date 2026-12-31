using UnityEngine;

public class TurnoJogador : MonoBehaviour
{
    [SerializeField] private bool turnoJogador;
    public SistemaCombate sistemaDeCombate;
    public InicioDeJogo inicioDeJogo;
    public TurnoResetaCartas turnoResetaCartas;
    public ControlaTurnos controlaTurno;
    public FluxoDeJogo fluxoDeJogo;
    
    void Start()
    {
        sistemaDeCombate = FindFirstObjectByType<SistemaCombate>();
        inicioDeJogo = GetComponent<InicioDeJogo>();
        turnoResetaCartas = GetComponent<TurnoResetaCartas>();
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

        controlaTurno.RegistraNovoTurno();

        if (controlaTurno.GetTurnoAtual() >= 3) // Impede que o jogador compre outra carta no turno em que ele começar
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
