using UnityEngine;

public class HudTelaAtaqueHabilidade : MonoBehaviour
{
    public GameObject telaAtaqueHabilidade;
    public GameObject telaDescricao;
    public void AbreTelaAtaqueHabilidade()
    {
        telaAtaqueHabilidade.SetActive(true);
    }

    public void FechaTelaAtaqueHabilidade()
    {
        telaAtaqueHabilidade.SetActive(false);
    }

    public void AbreTelaDescricao()
    {
        telaDescricao.SetActive(true);
    }

    public void FechaTelaDescricao()
    {
        telaDescricao.SetActive(false);
    }
}
