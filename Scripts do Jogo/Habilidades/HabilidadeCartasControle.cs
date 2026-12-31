using System;
using TMPro;
using UnityEngine;

public class HabilidadeCartasControle : MonoBehaviour
{
    
    public HudTelaAtaqueHabilidade hudTelaAtaqueHabilidade;
    public AtaqueCartasControle ataqueCartasControle;
    public TextMeshProUGUI textoDoBotaoHabilidade;
    public TextMeshProUGUI textoDescricaoDaHabilidade;
    private int preco;
    private string duracao;
    public GameObject telaDescricao;
    public TextMeshProUGUI textoBotaoAtiva;
    public TextMeshProUGUI textoDuracao;
    

    public void Start()
    {
        ataqueCartasControle = FindFirstObjectByType<AtaqueCartasControle>();
        hudTelaAtaqueHabilidade = FindFirstObjectByType<HudTelaAtaqueHabilidade>();
    }
    public void MudaInformacaoDaHabilidade()
    {
        textoDoBotaoHabilidade.text = ataqueCartasControle.GetCartaPrint().listaHabilidade[0].nomeHabilidade;
    }
    public void BotaoMostraHabilidade()
    {
        if (VerificaPatenteDaCarta() == true)
        {
            ataqueCartasControle.GetCartaPrint().listaHabilidade[0].SetHabilidadeAtiva(true);

            textoDescricaoDaHabilidade.text = ataqueCartasControle.GetCartaPrint().listaHabilidade[0].descricaoHabilidade;

            hudTelaAtaqueHabilidade.AbreTelaDescricao();

            MostraDuracaoHabilidade();

            AtualizaPreco();
        }
    }
    public bool VerificaPatenteDaCarta()
    {
        if(ataqueCartasControle.GetCartaPrint().dados.patente == ">")
        {
            textoDoBotaoHabilidade.text = "Desbloqueie com Patente Nível 2";

            return false;
        }
        else if(ataqueCartasControle.GetCartaPrint().dados.patente == ">>")
        {
            return true;
        }

        return false;
    }
    
    public void BotaoVoltar()
    {
        hudTelaAtaqueHabilidade.FechaTelaDescricao();
    }
    public void MostraDuracaoHabilidade()
    {
        duracao = ataqueCartasControle.GetCartaPrint().listaHabilidade[0].tipoDeDuracao;

        textoDuracao.text = $"Tipo de Duração : {duracao}";
    }
    public void AtualizaPreco()
    {
        preco = ataqueCartasControle.GetCartaPrint().listaHabilidade[0].preco;

        if(preco == 0)
        {
            textoBotaoAtiva.text = "Ativar";
        }
        else if(preco > 0)
        {
            textoBotaoAtiva.text = $"Ative por {preco} créditos";
        }
        else
        {
            Debug.Log("Erro");
        }
    }
    public void BotaoAtivarHabilidade()
    {

    }
    
    
    public void RecebeInformacoesDaCarta()
    {
        MudaInformacaoDaHabilidade();
        VerificaPatenteDaCarta();
    }
}
