using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class CartaRuntime
{
    public int ID;
    public string tipoCarta;
    public string especieSelecionada;
    public string nome;
    public string nomeAtaqueSelecionado;
    public int ataqueAtual;
    public int ataqueOriginal;
    public int vidaAtual;
    public int vidaMaxima;
    public int couracaAtual;
    public int couracaMaxima;
    public int reacao;
    public int reacaoOriginal;
    public string patente;
    public int ataqueSelecionado_ID;

    public CartaDaCena cartaCena;
    public CartaOriginal cartaOriginal;
    public UICard uiCard;

    public void Inicializar(int ID)
    {
        //ID vem de fora

        this.ID = ID;
        tipoCarta = cartaOriginal.tipoCarta;
        especieSelecionada = cartaOriginal.especie.ToString();
        nome = cartaOriginal.nome;
        ataqueAtual = cartaOriginal.ataque;
        ataqueOriginal = cartaOriginal.ataqueOriginal;
        vidaAtual = cartaOriginal.vida;
        vidaMaxima = cartaOriginal.vidaMaxima;
        couracaAtual = cartaOriginal.couracaAtual;
        couracaMaxima = cartaOriginal.couracaMaxima;
        reacao = cartaOriginal.reacao;
        reacaoOriginal = cartaOriginal.reacaoOriginal;
        patente = cartaOriginal.patente;
        ataqueSelecionado_ID = cartaOriginal.ataqueSelecionado_ID;
        nomeAtaqueSelecionado = cartaOriginal.nomeAtaqueSelecionado;
    }
}
