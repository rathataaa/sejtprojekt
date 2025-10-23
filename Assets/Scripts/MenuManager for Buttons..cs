using UnityEngine;

public class Menu : MonoBehaviour
{
    public GameObject Videopanel;
    public GameObject Goalpanel;

    public GameObject Merchpanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
        public void changeThat(string nameOfPanel)
    
    {
        Videopanel.SetActive(nameOfPanel == "EUROCHAMPS");
        Goalpanel.SetActive(nameOfPanel == "GOALSCORE");
        Merchpanel.SetActive(nameOfPanel == "Spurs Merch");
    }
}
