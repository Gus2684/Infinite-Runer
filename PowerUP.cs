using UnityEngine;

public enum TipoPowerUp { SuperVelocidad, Escudo, Multiplicador }

public class PowerUp : MonoBehaviour
{
    public TipoPowerUp tipo;
    public float duracion = 5f;
    public float intensidad = 2f;
}
