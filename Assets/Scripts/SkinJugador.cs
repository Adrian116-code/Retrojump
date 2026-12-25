using UnityEngine;

// Cambia el aspecto del jugador. El orden de la lista es el de los personajes del menu
[RequireComponent(typeof(Animator))]
public class SkinJugador : MonoBehaviour
{
    // Un hueco vacio significa el robot original
    [SerializeField] private AnimatorOverrideController[] Skins;

    public void Aplicar(int skin)
    {
        AnimatorOverrideController elegida = Buscar(skin);
        if (elegida != null) GetComponent<Animator>().runtimeAnimatorController = elegida;
    }

    public bool SonIguales(int skinA, int skinB)
    {
        return Buscar(skinA) == Buscar(skinB);
    }

    private AnimatorOverrideController Buscar(int skin)
    {
        return skin >= 0 && skin < Skins.Length ? Skins[skin] : null;
    }
}
