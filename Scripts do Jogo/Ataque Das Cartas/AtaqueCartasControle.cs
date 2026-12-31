using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AtaqueCartasControle : MonoBehaviour
{
    public HudMudaCorBotoes mudaCor;
    public HudTelaAtaqueHabilidade hudTelaAtaqueHabilidade;
    public TextMeshProUGUI textoEspecieDoAtaque; // Fica na descrição do ataque, junto ao tipo de efeito.
    public TextMeshProUGUI textoBotaoAtaqueII; //Texto do Botão.
    public TextMeshProUGUI textoBotaoAtaqueI; // Texto do Botão.
    public TextMeshProUGUI textoEfeitoDoAtaqueII; //Ex: Imune a reação, Avançar, Queimação Etc.
    public TextMeshProUGUI textoDescreveAtaque; //Descreve o Ataque ou o Efeito do Ataque
    public TextMeshProUGUI nomeCarta;
    private CartaDaCena cartaPrint;
    private bool primeiroAtaqueSelecionado;
    private bool segundoAtaqueSelecionado;

    private void Start()
    {
        mudaCor = FindFirstObjectByType<HudMudaCorBotoes>(); //Usado quando há um só script na cena
        hudTelaAtaqueHabilidade = FindFirstObjectByType<HudTelaAtaqueHabilidade>();
    }
    public void SetCartaPrint(CartaDaCena _recebeCartaCena)
    {
        cartaPrint = _recebeCartaCena;
    }
    public CartaDaCena GetCartaPrint()
    {
        return cartaPrint;
    }
    public void NomeInformadoNaTela()
    {
        nomeCarta.text = cartaPrint.dados.nome;
    }
    public void MudaInformacoesDosBotoes()
    {
        textoBotaoAtaqueI.text = cartaPrint.listaAtaque[0].nome;
        textoBotaoAtaqueII.text = cartaPrint.listaAtaque[1].nome;

        textoEspecieDoAtaque.text = cartaPrint.listaAtaque[1].especie;

        GetCartaPrint().listaAtaque[1].AtualizaEfeito();

        textoEfeitoDoAtaqueII.text = cartaPrint.listaAtaque[1].GetEfeitoTexto();

        mudaCor.MudaCorBotaoAtaque();
    }
    public void BotaoSelecionaAtaqueII() //Ataque com o fator espécie
    {
        textoDescreveAtaque.text = $"{cartaPrint.listaAtaque[1].descricao} {cartaPrint.listaAtaque[1].regras}";

        primeiroAtaqueSelecionado = false;

        segundoAtaqueSelecionado = true;

        hudTelaAtaqueHabilidade.AbreTelaDescricao();
    }
    public void BotaoSelecionaAtaqueI() //Ataque neutro, causa dano normal a qualquer carta
    {
        textoDescreveAtaque.text = cartaPrint.listaAtaque[0].descricao;

        primeiroAtaqueSelecionado = true;

        segundoAtaqueSelecionado = false;

        hudTelaAtaqueHabilidade.AbreTelaDescricao();
    }
    public void Voltar()
    {
        hudTelaAtaqueHabilidade.FechaTelaDescricao();
    }

    public void BotaoAtivaAtaque()
    {
        if(primeiroAtaqueSelecionado == true)
        {
            GetCartaPrint().dados.nomeAtaqueSelecionado = GetCartaPrint().listaAtaque[0].nome;
            GetCartaPrint().uiCarta.AtualizarUI(cartaPrint.dados);

            GetCartaPrint().listaAtaque[0].SetAtaqueAtivado(true);
            GetCartaPrint().listaAtaque[1].SetAtaqueAtivado(false);
        }
        else if(segundoAtaqueSelecionado == true)
        {
            GetCartaPrint().dados.nomeAtaqueSelecionado = GetCartaPrint().listaAtaque[1].nome;
            GetCartaPrint().uiCarta.AtualizarUI(cartaPrint.dados);

            GetCartaPrint().listaAtaque[0].SetAtaqueAtivado(false);
            GetCartaPrint().listaAtaque[1].SetAtaqueAtivado(true);
        }
    }
    public void RecebeInformacoesDaCarta(CartaDaCena _cartaSelecionada)
    {
        SetCartaPrint(_cartaSelecionada);

        NomeInformadoNaTela();
        MudaInformacoesDosBotoes();
    }
}   
