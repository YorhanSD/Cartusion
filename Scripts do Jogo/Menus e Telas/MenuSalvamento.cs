using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuSalvamento : MonoBehaviour
{
    public string cenaInicial;
    public string cenaEscolhePersonagem;
    public GameObject telaSalvos;
    public GameObject telaExcluir;
    public void BotaoTelaExcluirSalvamento()
    {
        telaExcluir.SetActive(true);
    }
    public void BotaoTelaCampanhasSalvas()
    {
        telaSalvos.SetActive(true);
    }
    public void BotaoVoltar()
    {
        telaExcluir.SetActive(false);
        telaSalvos.SetActive(false);
    }
    public void BotaoNovoJogo()
    {
        if (cenaEscolhePersonagem == null)
            return;
        SceneManager.LoadScene(cenaEscolhePersonagem);
    }
    public void BotaoVoltarAoMenuInicial()
    {
        if (cenaInicial == null)
            return;
        SceneManager.LoadScene(cenaInicial);
    }
}
