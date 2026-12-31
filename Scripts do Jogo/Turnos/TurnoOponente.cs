using UnityEngine;

public class TurnoOponente : MonoBehaviour
{
    [SerializeField] private bool turnoOponente;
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

        controlaTurno.RegistraNovoTurno();

        if (controlaTurno.GetTurnoAtual() >= 3) // Impede que o oponente compre outra carta no turno em que ele começar
        {
            inicioDeJogo.fluxoDeJogo.ControleDeFluxoOponente();
        }

        Cursor.visible = false;

        controlaTurno.VerificaEfeitosDosAtaques();

        turnoResetaCartas.ResetaUltimoIDCasas();

        turnoResetaCartas.ResetaMovimentoDasCartas();

        turnoResetaCartas.TiraOsEfeitosDosAtaques();
    }
}
