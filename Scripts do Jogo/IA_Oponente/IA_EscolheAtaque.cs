using UnityEngine;

public class IA_EscolheAtaque : MonoBehaviour
{
    public BaralhoOponente baralho_Oponente;
    public BaralhoDeCartasDefensivasDoOponente baralhoDeCartasDefensivasDoOponente;
    public SistemaCombate sistemaCombate;

    void Start()
    {
        baralho_Oponente = FindFirstObjectByType<BaralhoOponente>();
        sistemaCombate = FindFirstObjectByType<SistemaCombate>();
        baralhoDeCartasDefensivasDoOponente = FindFirstObjectByType<BaralhoDeCartasDefensivasDoOponente>();
    }
    public void SetEscolheAtaqueDaCarta(CartaDaCena _carta)
    {
        _carta.listaAtaque[1].SetAtaqueAtivado(true);

        _carta.dados.nomeAtaqueSelecionado = _carta.listaAtaque[1].nome;
        sistemaCombate.AplicaEfeitosNoAtacante(_carta);
        _carta.uiCarta.AtualizarUI(_carta.dados);

        Debug.Log($"IA definiu o Ataque : {_carta.listaAtaque[1].nome} para a Carta : {_carta.dados.nome}");
    }
    public void SetEscolheAtaqueDaCartaDefensiva(CartaDeDefesaDaCena _carta)
    {
        _carta.listaAtaque[1].SetAtaqueAtivado(true);
        _carta.dados.nomeAtaqueSelecionado = _carta.listaAtaque[1].nome; // Faz o nome receber o nome do ataque
        _carta.uiCarta.AtualizarUI(_carta.dados); // Atualiza UI da Carta
    }
}
