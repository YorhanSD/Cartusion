using UnityEngine;

public class LeitorDeEfeitos : MonoBehaviour
{
    public CartaDaCena estaCarta;
    private CartaDinamicaDaCena recebeCartaDinamica;

    private void Start()
    {
        estaCarta = GetComponent<CartaDaCena>();
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Carta Consumivel") && this.gameObject.CompareTag("Carta Jogador") || collision.gameObject.CompareTag("Carta Consumivel") && this.gameObject.CompareTag("Carta Oponente"))
        {
            recebeCartaDinamica = collision.GetComponent<CartaDinamicaDaCena>();

            if (recebeCartaDinamica.GetCartaDinamicaAtivada() == false)
                return;

            if(recebeCartaDinamica.nome == "Promoção")
            {
                estaCarta.dados.patente = ">>";

                estaCarta.ResetarTodosOsAtributosDaCarta(estaCarta.cartaBase);

                estaCarta.dados.ataqueAtual += 20;
                estaCarta.dados.reacao += 20;
                estaCarta.dados.vidaMaxima += 20;
                estaCarta.dados.couracaMaxima += 20;

                estaCarta.dados.vidaAtual = estaCarta.dados.vidaMaxima;
                estaCarta.dados.couracaAtual = estaCarta.dados.couracaMaxima;

                estaCarta.uiCarta.AtualizarUI(estaCarta.dados);
            }

            if (recebeCartaDinamica.nome == "Melhoria Repentina")
            {
                estaCarta.aplicaEfeitoDoAtaque.SetNocauteada(false);
                estaCarta.aplicaEfeitoDoAtaque.SetSangrando(false);
                estaCarta.aplicaEfeitoDoAtaque.SetQueimando(false);
                estaCarta.aplicaEfeitoDoAtaque.SetDoente(false);
            }

            if (recebeCartaDinamica.nome == "Parada Técnica")
            {
                estaCarta.aplicaEfeitoDoAtaque.SetNocauteada(false);
            }

            if (recebeCartaDinamica.nome == "Mangual Poderoso")
            {
                estaCarta.dados.couracaAtual -= 50;
                estaCarta.uiCarta.AtualizarUI(estaCarta.dados);
            }
        }
    }
}
