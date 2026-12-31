using UnityEngine;

public class VerificaDanoPorReacao : MonoBehaviour
{
    public SistemaCombate sistemaCombate;
    public CasaTemporaria casaTemporaria;
    public ControleDeDano controleDeDano;

    void Start()
    {
        controleDeDano = GetComponent<ControleDeDano>();
        casaTemporaria = GetComponent<CasaTemporaria>();
        sistemaCombate = GetComponent<SistemaCombate>();
    }

    public bool AtaqueDaCartaPermiteDanoPorReacao(CartaDaCena _cartaAtacante)
    {
        for (int i = _cartaAtacante.listaAtaque.Count - 1; i >= 0; i--)
        {
            Ataque _ataque = _cartaAtacante.listaAtaque[i];

            if (_ataque.GetAtaqueAtivado() == false)
                continue;

            if (_ataque.GetAtaqueAtivado() == true && _cartaAtacante.aplicaEfeitoDoAtaque.GetImuneReacao() == true)
            {
                Debug.Log($"A carta : {_cartaAtacante.dados.nome} com seu Ataque: {_ataque.nome} possuí proteção contra a reação da carta adversária");
                return false;
            }
            else
            {
                return true;
            }
        }

        return true;
    }

    public bool DanoPorReacao(CartaDaCena _cartaAtacante, CartaDaCena _defende)
    {
        if (_cartaAtacante == null || _defende == null)
            return false;

        if (!AtaqueDaCartaPermiteDanoPorReacao(_cartaAtacante))
            return false;

        if (_cartaAtacante.dados.vidaAtual > 0 &&
            _cartaAtacante.dados.couracaAtual <= 0)
        {
            _cartaAtacante.dados.vidaAtual -= _defende.dados.reacao;

            controleDeDano.CriaPainelDano(
                _cartaAtacante.transform,
                _defende.dados.reacao
            );

            controleDeDano.CriaPainelEfeitoDoAtaque(
                _cartaAtacante.transform,
                "Reação"
            );

            Debug.Log($"Atacante: {_cartaAtacante.dados.nome} sofre: {_defende.dados.reacao} de Dano de Reação da Carta: {_defende.dados.nome}");

            if (_cartaAtacante.dados.vidaAtual <= 0)
            {
                sistemaCombate.VerificaMortePorReacao(_cartaAtacante);
                return true;
            }

            _cartaAtacante.uiCarta.AtualizarUI(_cartaAtacante.dados);
        }

        return true;
    }
}
