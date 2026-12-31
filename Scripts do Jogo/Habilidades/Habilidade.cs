using UnityEngine;

[CreateAssetMenu(fileName = "NovaHabilidade", menuName = "Habilidade/HabilidadeOriginal")]
public class Habilidade : ScriptableObject
{
    public int id;

    public string nomeHabilidade;

    public string tipoDeDuracao;

    public int preco;

    [TextArea(7, 7)]

    public string descricaoHabilidade;

    [TextArea(7, 7)]

    public string regras;

    [TextArea(7, 7)]

    public string condicao;

    private bool habilidadeAtivada;

    public bool imuneEstatistica;
    public bool reduzEstatistica;
    public bool aumentaEstatistica;
    public bool recuperaEstatistica;
    public bool aplicaEfeito;
    public bool removeEfeito;
    public bool converteDano;
    public bool transfereDano;

    public void SetHabilidadeAtiva(bool _ativada)
    {
        habilidadeAtivada = _ativada;
    }
    public bool GetHabilidadeAtiva()
    {
        return habilidadeAtivada;
    }
}
