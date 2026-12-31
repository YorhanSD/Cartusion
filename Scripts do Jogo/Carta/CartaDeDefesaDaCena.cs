using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.UI;

public class CartaDeDefesaDaCena : CartaDaCena
{
    [SerializeField] private int idCartaDefensiva;
    public bool eNucleo = false;
    public bool eNucleoOponente;
    public Regras_Jogo regras_Jogo;

    private void Start()
    {
        regras_Jogo = FindFirstObjectByType<Regras_Jogo>();
    }

    public void SetIDCartaDefensiva(int _id) // Este id serve apenas como filtro antes da partida começar.
    {
        idCartaDefensiva = _id;
    }
    public int GetIDCartaDefensiva() // Usar este id na hora de filtrar as cartas no baralho, a mesma lógica se aplica para as cartas dinâmicas
    {
        return idCartaDefensiva;
    }

    private void OnTriggerEnter2D(Collider2D _carta)
    {
        if (eNucleoOponente == false && eNucleo == true)
        {
            if (_carta.gameObject.CompareTag("Carta Oponente"))
            {
                if(dados.vidaAtual <= 0)
                {
                    regras_Jogo.PerdeuPorqueONucleoFoiDestruido();
                    regras_Jogo.ChamaTelaDeDerrota();
                }

            }
            else
            {
                if (dados.vidaAtual <= 0)
                {
                    regras_Jogo.ChamaTelaDeVitoria();
                }
            }
        }
    }
}
