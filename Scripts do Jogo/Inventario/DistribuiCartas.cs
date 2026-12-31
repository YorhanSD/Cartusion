using System.Collections.Generic;
using UnityEngine;

public class DistribuiCartas : MonoBehaviour
{
    public SalvaJogoPC salvaJogoPC;
    public List<CartaDaCena> cenaTemp = new List<CartaDaCena>();
    public List<CartaDaCena> bancoDeCartasSelecionadasPeloOponente = new List<CartaDaCena>();
    public List<CartaDaCena> bancoDeCartasSelecionadasPeloJogador = new List<CartaDaCena>();

    public void Awake()
    {
        salvaJogoPC = FindFirstObjectByType<SalvaJogoPC>();
    }
    public void Start()
    {
        FiltraCartasDoOponente();
        FiltraCartasDoJogador();
    }
    public void FiltraCartasDoJogador()
    {
        SalvaEscolhaPersonagem salvaEscolhaPersonagem = salvaJogoPC.PersonagemSalvo();
        //Debug.Log($"Personagem escolhido : {salvaEscolhaPersonagem.GetNomePersonagemEscolhido()}");

        for (int i = 0; i < 12; i++)
        {
            if (cenaTemp[i].dados.especieSelecionada == salvaEscolhaPersonagem.GetEspecieDominante() || cenaTemp[i].dados.especieSelecionada == salvaEscolhaPersonagem.GetEspecieRecessiva())
            {
                //Debug.Log($"Especie da Carta : {cenaTemp[i].dados.especieSelecionada}");
                //Debug.Log($"Especie Dominante : {salvaEscolhaPersonagem.GetEspecieDominante()} e Especie Recessiva : {salvaEscolhaPersonagem.GetEspecieRecessiva()}");

                bancoDeCartasSelecionadasPeloJogador.Add(cenaTemp[i]);
            }
        }
    }
    public void FiltraCartasDoOponente()
    {
        SalvaOponente salvaOponente = salvaJogoPC.OponenteSalvo();

        Debug.Log($"Oponente escolhido : {salvaOponente.GetNomeOponenteEscolhido()}");

        for (int i = 0; i < 12; i++)
        {
            if (cenaTemp[i].dados.especieSelecionada == salvaOponente.GetEspecieDominante() || cenaTemp[i].dados.especieSelecionada == salvaOponente.GetEspecieRecessiva())
            {
                Debug.Log($"Especie da Carta : {cenaTemp[i].dados.especieSelecionada}");

                Debug.Log($"Especie Dominante : {salvaOponente.GetEspecieDominante()} e Especie Recessiva : {salvaOponente.GetEspecieRecessiva()}");

                bancoDeCartasSelecionadasPeloOponente.Add(cenaTemp[i]);
            }
        }
    }
}
