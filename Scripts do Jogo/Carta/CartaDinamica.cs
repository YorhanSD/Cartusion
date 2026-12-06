using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "Nova Carta Dinâmica", menuName = "Carta Dinâmica/Carta Dinâmica Original")]
public class CartaDinamica : ScriptableObject
{
    public int id;

    public string tipo;

    public string nome;

    [TextArea(7, 7)]

    public string descricao;
}
