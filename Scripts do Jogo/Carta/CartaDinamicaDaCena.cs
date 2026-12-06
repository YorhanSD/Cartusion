using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CartaDinamicaDaCena: MonoBehaviour { 

    [SerializeField] private int ID;

    public string nome;
    public string descricao;
    public string tipo;

    public TextMeshProUGUI nomeTMPRO;
    public TextMeshProUGUI descricaoTMPRO;
    public TextMeshProUGUI tipoTMPRO;

    public CartaDinamica cartaDinamica;

    private bool ativada;

    public void SetCartaDinamicaAtivada(bool _ativada)
    {
        ativada = _ativada;
    }
    public bool GetCartaDinamicaAtivada()
    {
        return ativada;
    }
    public void SetIDCartaDinamica(int id)
    {
        ID = id;
    }

    public int GetIDCartaDinamica()
    {
        return ID;
    }

    [System.Obsolete]

    private void Start()
    {
        if(cartaDinamica == null)
        {
            return;
        }

        RecebeDados(cartaDinamica);
    }

    public void RecebeDados(CartaDinamica _cartaOriginalDinamica)
    {
        tipoTMPRO.text = _cartaOriginalDinamica.tipo;
        nomeTMPRO.text = _cartaOriginalDinamica.nome;
        descricaoTMPRO.text = _cartaOriginalDinamica.descricao;

        tipo = _cartaOriginalDinamica.tipo;
        nome = _cartaOriginalDinamica.nome;
        descricao = _cartaOriginalDinamica.descricao;
    }

    private void OnTriggerEnter2D(Collider2D _carta)
    {
        if(_carta.CompareTag("Carta Jogador") || _carta.CompareTag("Carta Oponente"))
        {
            if (GetCartaDinamicaAtivada() == true)
            {
                Destroy(this.gameObject);
            }
        }
    }
}
