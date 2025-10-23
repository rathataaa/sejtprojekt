using NUnit.Framework.Constraints;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class MathChanger : MonoBehaviour
{
    public TextMeshProUGUI voresText;
    public TextMeshProUGUI resultText; //Nyt felt til at vise resultater
    public int startingNumber = 5;
    private int currentNumber;

    private int clickCount = 0; //Tæller hvor mange gange man trykker

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentNumber = startingNumber;
        updateNumber();
        resultText.gameObject.SetActive(true); //Skjul resultatteksten i starten
    }

    public void minusNumber(int numberToSubtract)
    {
        currentNumber -= numberToSubtract;
        updateNumber();
        CountClick();
    }
   public void plusNumber(int numberToPlus)
    {
        currentNumber += numberToPlus;
        updateNumber();
        CountClick();
    }

    private void updateNumber()
    {
        voresText.text = currentNumber.ToString();
    }

    private void CountClick()
    {
        clickCount++;

        if (clickCount >= 5) //Når man har trykket 5 gange
        {


            resultText.gameObject.SetActive(true);
            resultText.text = "KOM IGEN ARSENAL!";

            //Nulstil efter 10 tryk
            clickCount = 0;

            //skjul teksten igen efter lidt tid
            Invoke("HideResult", 2f); //skjul efter 2 seknder
        }
    }
    private void HideResult()
    {
        resultText.gameObject.SetActive(false);
            }
  }
           
             

    



