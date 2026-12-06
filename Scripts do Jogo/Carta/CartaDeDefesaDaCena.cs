using System.Collections;
using TMPro;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.UI;

public class CartaDeDefesaDaCena : CartaDaCena
{
    private int idCartaDefensiva;
    private string tipo;
    public CartaDeDefesa cartaDeDefesaOriginal;
    public void SetTipoDaCarta(string _recebeTipo)
    {
        tipo = _recebeTipo;
    }
    public string GetTipoDaCarta()
    {
        return tipo;
    }
    private void Start()
    {
        //cartaDaCena.cartaBase = cartaDeDefesaOriginal;

        SetTipoDaCarta(cartaDeDefesaOriginal.tipo);
    }
    public void SetIDCartaDefensiva(int _id) // Este id serve apenas como filtro antes da partida começar.
    {
        idCartaDefensiva = _id;
    }
    public int GetIDCartaDefensiva() // Usar este id na hora de filtrar as cartas no baralho, a mesma lógica se aplica para as cartas dinâmicas
    {
        return idCartaDefensiva;
    }

}
