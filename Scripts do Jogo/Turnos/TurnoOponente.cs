using UnityEngine;

public class TurnoOponente : MonoBehaviour
{
    private bool turnoOponente;
    public InicioDeJogo inicioDeJogo;
    public TurnoResetaCartas turnoResetaCartas;
    public ControlaTurnos controlaTurno;

    void Start()
    {
        inicioDeJogo = GetComponent<InicioDeJogo>();
        turnoResetaCartas = GetComponent<TurnoResetaCartas>();
        controlaTurno = GetComponent<ControlaTurnos>();
    }
    public void SetTurnoOponente(bool _eTurnoOponente)
    {
        turnoOponente = _eTurnoOponente;
    }
    public bool GetTurnoOponente()
    {
        return turnoOponente;
    }
    public void ChamaTurnoOponente()
    {
        Debug.Log("Turno do Oponente");

        SetTurnoOponente(true);

        if (inicioDeJogo.GetOponenteComecou() == false && inicioDeJogo.GetJogadorComecou() == false) // Impede que o oponente compre outra carta no turno em que ele começar
        {
            inicioDeJogo.fluxoDeJogo.ControleDeFluxoOponente();
        }

        if (inicioDeJogo.GetOponenteComecou() == false)
        {
            controlaTurno.AtualizaNumeroTurno(1);
            controlaTurno.AtualizaTextoTurno();
        }

        Cursor.visible = false;

        controlaTurno.VerificaEfeitosDosAtaques();

        turnoResetaCartas.ResetaUltimoIDCasas();

        turnoResetaCartas.ResetaMovimentoDasCartas();

        turnoResetaCartas.TiraOsEfeitosDosAtaques();
    }
}
