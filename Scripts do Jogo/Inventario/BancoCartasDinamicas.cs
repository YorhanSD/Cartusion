using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class BancoCartasDinamicas : MonoBehaviour
{
    public List<CartaDinamicaDaCena> geralCartaDinamicaLista = new();

    public int contaID = 0;
    public int numeroTotalDeCartasAtualmente;

    void Awake()
    {
        CriarCartasDaCena();
    }

    public void CriarCartasDaCena()
    {
        for (int i = 0; i < numeroTotalDeCartasAtualmente; i++)
        {
            geralCartaDinamicaLista[i].SetIDCartaDinamica(contaID);

            contaID++;
        }
    }
}
