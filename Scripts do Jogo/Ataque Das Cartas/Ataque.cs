using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "NovoAtaque", menuName = "Ataque/AtaqueOriginal")]
public class Ataque : ScriptableObject
{
    public int id;

    public string nome;

    [TextArea(7, 7)]

    public string descricao;

    [TextArea(7, 7)]

    public string regras;

    public string especie;

    public bool imuneReacao;

    public bool ignoraCouraca;

    public bool nocauteia;

    public bool sangramento;

    public bool queimadura;

    public bool removeCouraca;

    public bool virose;

    public bool repulsao;

    public bool reposicionar;

    public bool avancar;

    public bool iluminar;

    public bool encantar;

    private bool ataqueAtivado;

    private string textoEfeitoGuardado;

    public void AtualizaEfeito()
    {
        if(imuneReacao == true)
        {
            SetGuardarTextoEfeito("Imune a Reação");
        }

        if (ignoraCouraca == true)
        {
            SetGuardarTextoEfeito("Ignora Couraça");
        }

        if (nocauteia == true)
        {
            SetGuardarTextoEfeito("Nocauteia");
        }

        if (sangramento == true)
        {
            SetGuardarTextoEfeito("Causa Ferimento");
        }

        if (repulsao == true)
        {
            SetGuardarTextoEfeito("Repele o Alvo");
        }

        if (queimadura == true)
        {
            SetGuardarTextoEfeito("Queimação");
        }

        if (virose == true)
        {
            SetGuardarTextoEfeito("Virose");
        }

        if (avancar == true)
        {
            SetGuardarTextoEfeito("Ultrapassa o Oponente");
        }

        if (iluminar == true)
        {
            SetGuardarTextoEfeito("Remove Efeitos");
        }
    }
    public void SetGuardarTextoEfeito(string _textoEfeito)
    {
        textoEfeitoGuardado = _textoEfeito;
    }
    public string GetEfeitoTexto()
    {
        return textoEfeitoGuardado;
    }
    public void SetAtaqueAtivado(bool _ataqueAtivado)
    {
        ataqueAtivado = _ataqueAtivado;
    }
    public bool GetAtaqueAtivado()
    {
        return ataqueAtivado;
    }
}
