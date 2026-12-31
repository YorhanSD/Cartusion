using TMPro;
using UnityEngine;

public class Resolucoes : MonoBehaviour
{
    public TextMeshProUGUI textoResolucao;
    public int contagem = 2;
    private const string ChaveLargura = "Largura_Salva";
    private const string ChaveAltura = "Altura_Salva";
    private const string ChaveTemResolucao = "Resolucao_Salva";
    private const string ChaveModoJanela = "ModoJanela_Salvo";
    private const int LarguraPadrao = 1920;
    private const int AlturaPadrao = 1080;
    private bool modoJanela = false;

    void Start()
    {
        if (PlayerPrefs.GetInt(ChaveTemResolucao, 0) == 1)
        {
            int largura = PlayerPrefs.GetInt(ChaveLargura, LarguraPadrao);
            int altura = PlayerPrefs.GetInt(ChaveAltura, AlturaPadrao);
            AplicarResolucao(largura, altura, salvar: false);
        }
    }

    public void BotaoDefineTextoEResolucao()
    {
        if (contagem < 3)
        {
            contagem++;
        }
        else
        {
            contagem = 0;
        }

        if (contagem == 3)
        {
            textoResolucao.text = "[2K] 2560 X 1440";
            AplicarResolucao(2560,1440);
        }
        else if (contagem == 2)
        {
            textoResolucao.text = "[FULL HD] 1920 X 1080";
            AplicarResolucao(1920, 1080);
        }
        else if (contagem == 1)
        {
            textoResolucao.text = "[NOTEBOOK] 1366 X 768";
            AplicarResolucao(1366, 768);
        }
        else if (contagem == 0)
        {
            textoResolucao.text = "[HD] 1280 X 720";
            AplicarResolucao(1280, 720);
        }
        
    }

    private void AplicarResolucao(int largura, int altura, bool salvar = true)
    {
        bool estaEmJanela = PlayerPrefs.GetInt(ChaveModoJanela, 0) == 1;
        FullScreenMode modoAtual = estaEmJanela
            ? FullScreenMode.Windowed
            : FullScreenMode.FullScreenWindow;

        Screen.SetResolution(largura, altura, modoAtual);

        if (salvar)
        {
            PlayerPrefs.SetInt(ChaveLargura, largura);
            PlayerPrefs.SetInt(ChaveAltura, altura);
            PlayerPrefs.SetInt(ChaveTemResolucao, 1);
            PlayerPrefs.Save();
        }
    }

    public void BotaoAplicaModoJanela()
    {
        modoJanela = !modoJanela;
        Screen.fullScreen = modoJanela;
    }
}
