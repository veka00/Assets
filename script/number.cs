using UnityEngine;

public class number : MonoBehaviour
{
    
    int number1 = 10;
    int number2 = 7;
    void Start()
    {
       
       int number3 = number1;
       number1 = number2;
       number2 = number3;

      Debug.Log(number1);
      Debug.Log(number2);
      Debug.Log(number3);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
      