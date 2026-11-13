using UnityEngine;

public class DestruirEmPartes : MonoBehaviour
{
    [SerializeField] private GameObject modeloInteiro;
    [SerializeField] private GameObject fragmentos;
    [SerializeField] private float raioExplosao = 5f;
    [SerializeField] private float forcaExplosao = 300f;

    // Define aqui a ordem dos fragmentos. Cada toque liberta dois nomes.
    [SerializeField]
    private string[] ordemDosFragmentos =
    {
        "node_0_cell.001",
        "node_0_cell.007",
        "node_0_cell.010",
        "node_0_cell.011"
    };

    [SerializeField, Min(1)] private int fragmentosPorToque = 2;

    private int fragmentosLibertados;
    private bool fragmentosApresentados;
    private bool explosaoConcluida;

    public void AvancarEtapa()
    {
        if (modeloInteiro == null || fragmentos == null)
        {
            Debug.LogError("Atribui Modelo Inteiro e Fragmentos no Inspector.", this);
            return;
        }

        if (explosaoConcluida)
            return;

        if (!fragmentosApresentados)
        {
            ApresentarFragmentos();
            fragmentosApresentados = true;
            Debug.Log("Fragmentos apresentados, ainda juntos. Toque novamente para os libertar dois a dois.", this);
            return;
        }

        Rigidbody[] corpos = ObterFragmentos();
        int totalNaOrdem = Mathf.Min(ordemDosFragmentos.Length, corpos.Length);

        if (fragmentosLibertados < totalNaOrdem)
        {
            int limite = Mathf.Min(fragmentosLibertados + fragmentosPorToque, totalNaOrdem);
            for (int i = fragmentosLibertados; i < limite; i++)
                LibertarFragmentoPorNome(corpos, ordemDosFragmentos[i]);

            Debug.Log($"Libertados {limite} de {totalNaOrdem} fragmentos, pela ordem definida.", this);
            fragmentosLibertados = limite;
            return;
        }

        LibertarTudoComExplosao(corpos);
        Debug.Log("Todos os fragmentos foram espalhados pela explosão.", this);
        explosaoConcluida = true;
    }

    private Rigidbody[] ObterFragmentos()
    {
        return fragmentos.GetComponentsInChildren<Rigidbody>(true);
    }

    private void ApresentarFragmentos()
    {
        modeloInteiro.SetActive(false);
        fragmentos.SetActive(true);

        foreach (Rigidbody rb in ObterFragmentos())
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    private void LibertarFragmentoPorNome(Rigidbody[] corpos, string nome)
    {
        foreach (Rigidbody rb in corpos)
        {
            if (rb.gameObject.name != nome)
                continue;

            AfastarDoCentro(rb, 0.15f);
            rb.useGravity = true;
            rb.isKinematic = false;
            return;
        }

        Debug.LogWarning($"Fragmento '{nome}' não encontrado dentro de Fragmentos.", this);
    }

    private void LibertarTudoComExplosao(Rigidbody[] corpos)
    {
        foreach (Rigidbody rb in corpos)
        {
            rb.useGravity = true;
            rb.isKinematic = false;
            rb.AddExplosionForce(forcaExplosao, transform.position, raioExplosao);
        }
    }

    private void AfastarDoCentro(Rigidbody rb, float distancia)
    {
        Vector3 direcao = rb.worldCenterOfMass - transform.position;
        if (direcao.sqrMagnitude > 0.0001f)
            rb.position += direcao.normalized * distancia;
    }
}
