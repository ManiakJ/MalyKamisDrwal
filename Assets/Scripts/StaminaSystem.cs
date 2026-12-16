
using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using StarterAssets;
public class StaminaSystem : MonoBehaviour
{


    public float PlayerSpeed = 10f;
    private float StaminaAmmount = 100;
    private float StaminaMax = 100;
    private bool Sprint = false;
    private bool Mouse = false;
    private bool Space = false;
    private bool StopRegeneration = false;
    private bool RegenerationPause = false;
    private StarterAssetsInputs inputs;
    private CharacterController characterController;

 

    public Image StaminaBar;

    private void Start()
    {

        inputs = GetComponent<StarterAssetsInputs>();
        characterController = GetComponent<CharacterController>();

    }


    void Update()
    {


        // Przyspieszanie 
        if (Keyboard.current.leftShiftKey.wasPressedThisFrame)
        {

            Sprint = true;
            StopRegeneration = true;
            if (StopRegeneration)
            {
                StartCoroutine(stamina());
            }

        }
        //przywrócenie normalnej prędkości
        if (Keyboard.current.leftShiftKey.wasReleasedThisFrame)
        {
            Sprint = false;
            StopRegeneration = false;
            StartCoroutine(StaminaRecovery(false));
        }
        //uderzenie lewym przyciskiem myszy
        if (UnityEngine.InputSystem.Mouse.current.leftButton.wasPressedThisFrame) 
        {
            Mouse = true;
            StopRegeneration = true;
            if (StopRegeneration)
            {
                RegenerationPause = true;
                StartCoroutine(stamina());
            }
        }

        if (UnityEngine.InputSystem.Mouse.current.leftButton.wasReleasedThisFrame)
        {
            Mouse = false;
            StopRegeneration = false;
            if (!StopRegeneration)
            {
                StartCoroutine(StaminaRecovery(true));
            }

            
        }
        //obsługa skosku
        if (StaminaAmmount > 20)
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                Space = true;
                StopRegeneration = true;
                if (StopRegeneration)
                {
                    RegenerationPause = true;
                    StartCoroutine(stamina());
                }
            }
        }
            if (Keyboard.current.spaceKey.wasReleasedThisFrame)
            {
                Space = false;
                StopRegeneration = false;
                if (!StopRegeneration)
                {
                    StartCoroutine(StaminaRecovery(true));
                }
            }
        


        if (inputs != null)
        {
            if (StaminaAmmount <= 0) inputs.sprint = false;
            if (StaminaAmmount < 20) inputs.jump = false;
        }
    }

    IEnumerator stamina()
    {
        if (Sprint == true || Mouse == true || Space == true)
        {
            while (StaminaAmmount > 0 && (Sprint == true || Mouse == true || Space == true))
            {

                Debug.Log("ilosc" + StaminaAmmount);
                if (Sprint)
                {
                    StaminaAmmount = StaminaAmmount - 1;
                    PlayerSpeed = 10f;
                    StaminaBar.fillAmount = StaminaAmmount / StaminaMax;
                    Debug.Log("ilosc" + StaminaAmmount);
                }
                if (Mouse == true && StaminaAmmount >= 20)
                {
                    StaminaAmmount = StaminaAmmount - 20;
                    StaminaBar.fillAmount = StaminaAmmount / StaminaMax;
                    Debug.Log("ilość po uderzeniu" + StaminaAmmount);
                }
                if (Space == true && StaminaAmmount >= 20)
                {
                    StaminaAmmount = StaminaAmmount - 20;
                    StaminaBar.fillAmount = StaminaAmmount / StaminaMax;
                    Space = false; // zerujemy od razu, żeby trzymanie Spacji nie zabierało staminy w powietrzu
                    Debug.Log("ilość po skoku" + StaminaAmmount);
                }
                yield return new WaitForSeconds(0.1f);
            }
        }

        PlayerSpeed = 2f;

        if (inputs != null)
        {
            if (StaminaAmmount <= 0) inputs.sprint = false;
            if (StaminaAmmount < 20) inputs.jump = false;
        }

        // Jeśli gracz tylko skoczył (nie biegnie i nie atakuje), odpal regenerację
        if (!Sprint && !Mouse)
        {
            StopRegeneration = false;
            StartCoroutine(StaminaRecovery(false));
        }
    }
    IEnumerator StaminaRecovery(bool Attack) // pętla sie wykonuje nawet jak w międzyczasie kliknę lewym przyciskiem myszy
    {
        if (Attack == true)
        {
            Debug.Log("Po uderzeniu");
            yield return new WaitForSeconds(5f);
            Attack = false;
            RegenerationPause = false;
        }


            while (StaminaAmmount < 100 && Sprint == false && Mouse == false && RegenerationPause == false) 
            {
                Debug.Log("Odnawianie");
                Debug.Log("ilosc" + StaminaAmmount);
                StaminaAmmount = StaminaAmmount + 1;
                Debug.Log("ilosc" + StaminaAmmount);
            StaminaBar.fillAmount =  + StaminaAmmount/StaminaMax;
                yield return new WaitForSeconds(0.1f);
            }

        
    }
}