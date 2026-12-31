using UnityEngine;

public class Configuracoes : MonoBehaviour
{
    public GameObject TelaConfiguracoes;

    public void BotaoVoltar()
    {
        TelaConfiguracoes.SetActive(false);
    }
}
