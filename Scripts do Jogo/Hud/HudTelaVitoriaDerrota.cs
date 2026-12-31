using TMPro;
using UnityEngine;

public class HudTelaVitoriaDerrota : MonoBehaviour
{
    public GameObject telaDeVitoria;
    public GameObject telaDeDerrota;
    public TextMeshProUGUI motivoDerrota;
    public TextMeshProUGUI motivoVitoria;

    public void EstorouOTempo()
    {
        motivoDerrota.text = "Você estorou o tempo !";
    }
    public void FicouSemCartasDoTipoCriaturaNoCampo()
    {
        motivoDerrota.text = "Você ficou sem criaturas no campo !";
    }
    public void SeuNucleoFoiDestruido()
    {
        motivoDerrota.text = "Seu núcleo foi destruido !";
    }
    public void DestruiuONucleoOponente()
    {
        motivoVitoria.text = "Parabéns, você destruiu o núcleo adversário !";
    }

    public void AdversarioFicouSemCriaturas()
    {
        motivoVitoria.text = "Parabéns, você limpou o campo do oponente !";
    }
    public void AtivaTela_Vitoria()
    {
        telaDeVitoria.SetActive(true);
    }
    public void AtivaTela_Derrota()
    {
        telaDeDerrota.SetActive(true);
    }
}
