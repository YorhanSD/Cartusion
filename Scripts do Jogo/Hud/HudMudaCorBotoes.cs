using UnityEngine;
using UnityEngine.UI;

public class HudMudaCorBotoes : MonoBehaviour
{
    public AtaqueCartasControle ataqueCartasControle;
    public Image imagemDoBotaoAtaque;
    public Image imagemDoPainelEspecie;
    
    void Start()
    {
        ataqueCartasControle = FindFirstObjectByType<AtaqueCartasControle>();
    }

    public void MudaCorBotaoAtaque()
    {
        if (ataqueCartasControle.GetCartaPrint().listaAtaque[1].especie == "Tenebroso")
        {
            imagemDoBotaoAtaque.color = new Color32(130, 0, 0, 255); //Vermelho
            imagemDoPainelEspecie.color = new Color32(130, 0, 0, 255);
        }
        else if (ataqueCartasControle.GetCartaPrint().listaAtaque[1].especie == "Celestial")
        {
            imagemDoBotaoAtaque.color = new Color32(240, 230, 140, 255); //Kaki
            imagemDoPainelEspecie.color = new Color32(240, 230, 140, 255);
        }
        else if (ataqueCartasControle.GetCartaPrint().listaAtaque[1].especie == "Espacial")
        {
            imagemDoBotaoAtaque.color = new Color32(0, 0, 80, 255); //Azul
            imagemDoPainelEspecie.color = new Color32(0, 0, 80, 255);
        }
        else if (ataqueCartasControle.GetCartaPrint().listaAtaque[1].especie == "Extinto")
        {
            imagemDoBotaoAtaque.color = new Color32(160, 82, 45, 255); //Marrom
            imagemDoPainelEspecie.color = new Color32(160, 82, 45, 255);
        }
        else
        {
            Debug.Log("ERRO : O nome da espécie na carta não foi encontrado !");
        }
    }
}
