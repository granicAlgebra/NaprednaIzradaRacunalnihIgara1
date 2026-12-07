using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.VFX;

//Slajd 9: Space salje event "Eksplozija" u graf.
//Slajd 13 (dodatak): isti pritisak pali i bljesak point svjetla.
//Svjetlo je neobavezno - bez njega efekt radi isto.
public class ExplosionTrigger : MonoBehaviour
{
    [SerializeField] VisualEffect vfx;
    [SerializeField] string eventName = "Eksplozija";
    [SerializeField] Light flashLight;
    [SerializeField] AnimationCurve lightCurve = AnimationCurve.EaseInOut(0f, 1f, 0.3f, 0f);
    [SerializeField] float lightPeak = 8f;

    float age = 100f;

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (vfx == null)
            {
                //graf se radi na vjezbama; dok nije dodijeljen, ovo je jasnija poruka od NullReference
                Debug.LogError("ExplosionTrigger: polje vfx je prazno. Dodijeli VFX_Eksplozija u Inspectoru.");
            }
            else
            {
                vfx.SendEvent(eventName);
            }
            age = 0f;
        }

        age += Time.deltaTime;
        if (flashLight != null) flashLight.intensity = lightPeak * lightCurve.Evaluate(age);
    }
}
