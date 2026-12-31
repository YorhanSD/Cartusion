using UnityEngine;

public class Regras_Jogo : MonoBehaviour
{
    public HudTelaVitoriaDerrota telaVitoriaDerrota;

    // AMBOS OS JOGADORES TÊM 2 MINUTOS PARA JOGAR.

    // APÓS USAR 1 CARTA CONSUMÍVEL O JOGADOR PODE SACAR UMA CARTA DO MONTE DE CARTAS DEFENSIVAS.

    // SOMENTE CARTAS DE CRIATURA GERAM CRÉDITO.

    // SOMENTE CRIATURAS DERROTADAS POR BATALHA DÃO CRÉDITO.

    private void Start()
    {
        telaVitoriaDerrota = FindFirstObjectByType<HudTelaVitoriaDerrota>();   
    }
    public void GanhouPorqueDestruiuONucleoAdversario()
    {
        telaVitoriaDerrota.DestruiuONucleoOponente();
    }
    public void GanhouPorqueLimpouOCampoDoAdversario()
    {
        telaVitoriaDerrota.AdversarioFicouSemCriaturas();
    }
    public void PerdeuPorFaltaDeCriatura()
    {
        telaVitoriaDerrota.FicouSemCartasDoTipoCriaturaNoCampo();
    }
    public void PerdeuPorFaltaDeTempo()
    {
        telaVitoriaDerrota.EstorouOTempo();
    }
    public void PerdeuPorqueONucleoFoiDestruido()
    {
        telaVitoriaDerrota.SeuNucleoFoiDestruido();
    }
    public void ChamaTelaDeVitoria()
    {
        telaVitoriaDerrota.AtivaTela_Vitoria();
    }
    public void ChamaTelaDeDerrota()
    {
        telaVitoriaDerrota.AtivaTela_Derrota();
    }
}
