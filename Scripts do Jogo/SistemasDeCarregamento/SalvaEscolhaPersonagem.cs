using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class SalvaEscolhaPersonagem
{
    private int idPersonagem;
    private string nomePersonagem;
    private string pais;
    private string especieRecessiva;
    private string especieDominante;

    private int primeiraCarta;
    private int segundaCarta;
    private int terceiraCarta;
    private int quartaCarta;

    //public Personagem personagem;

    public void SetPrimeiraCarta(int _primeiraCarta)
    {
        primeiraCarta = _primeiraCarta;
    }
    public int GetPrimeiraCarta() {  return primeiraCarta; }

    public void SetSegundaCarta(int _segundaCarta)
    {
        segundaCarta = _segundaCarta;
    }
    public int GetSegundaCarta() { return segundaCarta; }

    public void SetTerceiraCarta(int _terceiraCarta)
    {
        terceiraCarta = _terceiraCarta;
    }
    public int GetTerceiraCarta() { return terceiraCarta; }

    public void SetQuartaCarta(int _quartaCarta)
    {
        quartaCarta = _quartaCarta;
    }
    public int GetQuartaCarta() { return quartaCarta; }

    public void SetEspecieDominente(string _especieDominante)
    {
        especieDominante = _especieDominante;
    }
    public string GetEspecieDominante()
    {
        return especieDominante;
    }
    public void SetEspecieRecessiva(string _especieRecessiva)
    {
        especieRecessiva = _especieRecessiva;
    }
    public string GetEspecieRecessiva()
    {
        return especieRecessiva;
    }
    public void SetNomePersonagemEscolhido(string _nomePersonagem)
    {
        nomePersonagem = _nomePersonagem;
    }
    public string GetNomePersonagemEscolhido()
    {
        return nomePersonagem;
    }
    public void SetPersonagemEscolhido(int _idPersonagem)
    {
        idPersonagem = _idPersonagem;
    }
    public int GetPersonagemEscolhido() 
    {  
        return idPersonagem; 
    }
    public string GetPais()
    {
        return pais;
    }
    public void SetPais(string _pais)
    {
        pais = _pais;
    }
}
