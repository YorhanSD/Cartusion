using TMPro;
using UnityEngine;

public class Graficos : MonoBehaviour
{
    private const string ChaveQualidadeGrafica = "QualidadeGrafica_Salva";

    public TextMeshProUGUI textoBotaoGrafico;

    public int contagem = 3;

    void Start()
    {
        int qualidadeSalva = PlayerPrefs.GetInt(ChaveQualidadeGrafica, QualitySettings.GetQualityLevel());
        QualitySettings.SetQualityLevel(qualidadeSalva, true);
    }

    public void BotaoDefineTextoEQualidade()
    {
        if(contagem < 4)
        {
            contagem++;
        }
        else
        {
            contagem = 0;
        }

        if(contagem == 4)
        {
            textoBotaoGrafico.text = "Ultra";
        }
        else if (contagem == 3)
        {
            textoBotaoGrafico.text = "Alto";
        }
        else if (contagem == 2)
        {
            textoBotaoGrafico.text = "Médio";
        }
        else if (contagem == 1)
        {
            textoBotaoGrafico.text = "Baixo";
        }
        else if (contagem == 0)
        {
            textoBotaoGrafico.text = "Muito Baixo";
        }

        DefinirQualidade(contagem);
    }
    private void DefinirQualidade(int nivel)
    {
        QualitySettings.SetQualityLevel(nivel, true);
        PlayerPrefs.SetInt(ChaveQualidadeGrafica, nivel);
        PlayerPrefs.Save();
    }
}
