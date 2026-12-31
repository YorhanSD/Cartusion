using UnityEngine;

public class FluxoDeJogo : MonoBehaviour
{
    public BaralhoOponente baralhoOponente;
    public BaralhoJogador baralhoJogador;

    public BaralhoDeCartasDefensivasDoJogador baralhoDeCartasDefensivasDoJogador;
    public BaralhoDeCartasDefensivasDoOponente baralhoDeCartasDefensivasDoOponente;

    public BaralhoDeCartasConsumiveisDoJogador baralhoDeCartasConsumiveisDoJogador;
    public BaralhoDeCartasConsumiveisDoOponente baralhoDeCartasConsumiveisDoOponente;

    public ControlaTurnos controlaTurnos;

    public int numeroDeFluxoJogador;
    public int numeroDeFluxoOponente;

    public void Start()
    {
        controlaTurnos = GetComponent<ControlaTurnos>();

        baralhoDeCartasDefensivasDoJogador = FindFirstObjectByType<BaralhoDeCartasDefensivasDoJogador>();
        baralhoDeCartasDefensivasDoOponente = FindFirstObjectByType<BaralhoDeCartasDefensivasDoOponente>();

        baralhoDeCartasConsumiveisDoJogador = FindFirstObjectByType<BaralhoDeCartasConsumiveisDoJogador>();
        baralhoDeCartasConsumiveisDoOponente = FindFirstObjectByType<BaralhoDeCartasConsumiveisDoOponente>();

        baralhoJogador = FindFirstObjectByType<BaralhoJogador>();
        baralhoOponente = FindFirstObjectByType<BaralhoOponente>();
    }
    public void ControleDeFluxoOponente()
    {
        if(numeroDeFluxoOponente == 0)
        {
            CriaCartaConsumivelOponente();

            numeroDeFluxoOponente++;
        }
        else if(numeroDeFluxoOponente == 1)
        {
            CriaCartaDeDefesaOponente();

            numeroDeFluxoOponente++;
        }
        else if(numeroDeFluxoOponente == 2)
        {
            CriaCartaDoOponente();

            numeroDeFluxoOponente = 0;
        }
    }
    public void ControleDeFluxoJogador()
    {
        if (numeroDeFluxoJogador == 0)
        {
            CriaCartaConsumivelJogador();

            numeroDeFluxoJogador++;
        }
        else if (numeroDeFluxoJogador == 1)
        {
            CriaCartaDeDefesaJogador();

            numeroDeFluxoJogador++;
        }
        else if (numeroDeFluxoJogador == 2)
        {
            CriaCartaDoJogador();

            numeroDeFluxoJogador = 0;
        }
    }
    public void PrimeirasTresCartasDoJogador()
    {
        baralhoJogador.GeraTresCartasAleatorias();
    }
    public void PrimeirasTresCartasDoOponente()
    {
       baralhoOponente.GeraTresCartasAleatorias();
    }
    public void CriaCartaDoJogador()
    {
        baralhoJogador.NumeroAleatorio();
    } 
    public void CriaCartaDoOponente()
    {
        baralhoOponente.GeraUmaCarta();
    }
    public void CriaCartaDeDefesaJogador()
    {
        baralhoDeCartasDefensivasDoJogador.CriaCartaDefensivaJogador();
    }
    public void CriaCartaDeDefesaOponente()
    {
        baralhoDeCartasDefensivasDoOponente.CriaCartaDefensivaOponente();
    }
    public void CriaCartaConsumivelJogador()
    {
        baralhoDeCartasConsumiveisDoJogador.CriaProximaCartaConsumivelJogador();
    }
    public void CriaCartaConsumivelOponente()
    {
        baralhoDeCartasConsumiveisDoOponente.CriaProximaCartaConsumivelOponente();
    }
}
