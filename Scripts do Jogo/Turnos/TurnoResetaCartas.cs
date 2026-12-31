using UnityEngine;

public class TurnoResetaCartas : MonoBehaviour
{
    public AplicaEfeitosDoTurnoSeguinte aplicaEfeitosDoTurnoSeguinte;
    public IA_MapeamentoDeCases ia_MapeamentoDeCases;
    public BancoCards bancoCartas;
    
    void Start()
    {
        aplicaEfeitosDoTurnoSeguinte = GetComponent<AplicaEfeitosDoTurnoSeguinte>();

        ia_MapeamentoDeCases = FindFirstObjectByType<IA_MapeamentoDeCases>();

        bancoCartas = FindFirstObjectByType<BancoCards>();
    }
    public void TiraOsEfeitosDosAtaques()
    {
        for (int i = bancoCartas.geralCartaCenaLista.Count - 1; i >= 0; i--) //Remove efeitos de trás pra frente do banco de cartas
        {
            CartaDaCena cartaCena = bancoCartas.geralCartaCenaLista[i];

            if (cartaCena == null)
                continue;

            if (cartaCena.aplicaEfeitoDoAtaque.GetNocauteada() == true) //Se ela ainda estiver nocauteada então
            {
                cartaCena.aplicaEfeitoDoAtaque.RemoveTempoNocauteada();

                break;
            }

            if (cartaCena.aplicaEfeitoDoAtaque.GetRepelido() == true)
            {
                cartaCena.aplicaEfeitoDoAtaque.SetRepelido(false);

                break;
            }
        }
    }
    public void ResetaMovimentoDasCartas()
    {
        for (int i = bancoCartas.geralCartaCenaLista.Count - 1; i >= 0; i--) 
        {
            CartaDaCena cartaCena = bancoCartas.geralCartaCenaLista[i];

            if (cartaCena == null)
                continue;

            if (cartaCena.aplicaEfeitoDoAtaque.GetNocauteada() == false)
            {
                cartaCena.estado.SetMoveuSe(false);
            }

            cartaCena.estado.SetPodeAtacar(true);
            cartaCena.estado.SetCartaSendoAtacada(false);
            cartaCena.estado.SetCartaEstaRepulsando(false);
        }
    }
    public void ResetaUltimoIDCasas()
    {
        if (ia_MapeamentoDeCases == null)
        {
            Debug.LogError("IA_MapeamentoDeCases não foi inicializado!");
            return;
        }

        foreach (Casa casaB in ia_MapeamentoDeCases.listaCase)
        {
            if (casaB.GetUltimoID() != -1)
            {
                casaB.SetUltimoID(-1);
            }
        }
    }
}
