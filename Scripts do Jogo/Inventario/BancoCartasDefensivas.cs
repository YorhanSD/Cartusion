using System.Collections.Generic;
using UnityEngine;

public class BancoCartasDefensivas : MonoBehaviour // Este banco serve apenas para guardar as cartas de defesa, para depois serem usadas em outros bancos
{
    public List<CartaDeDefesaDaCena> geralCartaDefesaLista = new(); // Baralho espelho, não recebe cartas clones

    public int contaID = 0;
    public int numeroTotalDeCartasAtualmente;

    void Awake()
    {
        CriarCartasDaCena();
    }

    public void CriarCartasDaCena()
    {
        for (int i = 0; i < numeroTotalDeCartasAtualmente; i++)
        {
            geralCartaDefesaLista[i].SetIDCartaDefensiva(contaID); // O id daqui serve para o jogador escolher a carta, e depois essa mesma carta pode ser filtrada no banco de cartas selecionadas

            contaID++;
        }
    }
}
