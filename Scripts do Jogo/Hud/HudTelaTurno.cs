using UnityEngine;

public class HudTelaTurno : MonoBehaviour
{
    public GameObject telaTurnoJogador;
    public GameObject telaTurnoOponente;

    private bool ativaTelaJogador;
    private bool ativaTelaOponente;

    void Start()
    {
        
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

}
