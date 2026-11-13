using UnityEngine;
using UnityEngine.InputSystem;

public class TestarDestruicao : MonoBehaviour
{
    [SerializeField] private DestruirEmPartes alvo;

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.mKey.wasPressedThisFrame)
        {
            if (alvo == null)
            {
                Debug.LogError("TestarDestruicao: atribua o campo Alvo no Inspector.", this);
                return;
            }

            alvo.AvancarEtapa();
        }
    }
}
