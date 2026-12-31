using UnityEngine;

//[CreateAssetMenu(fileName = "Nova Carta Defensiva", menuName = "Carta Defensiva/Carta Defensiva Original")]
public class CartaDeDefesa : ScriptableObject
{
    public int id;

    public string tipo;

    public string nome;

    public int ataque;

    public int reacao;

    public int vidaAtual;

    public int vidaMAX;

    public int couracaAtual;

    public int couracaMAX;
}
