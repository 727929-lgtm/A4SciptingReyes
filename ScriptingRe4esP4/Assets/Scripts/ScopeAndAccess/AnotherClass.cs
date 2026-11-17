using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnotherClass : MonoBehaviour
{
    //adding two public variables
    public int apples = 6;
    public int bananas = 7;


    private int stapler;
    private int sellotape;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void FruitMachine(int a, int b)
    {
        int answer;
        answer = a + b;
        Debug.Log("Fruit total is: " + answer);
    }

    public void OfficeSort (int a, int b)
    {
        int answer;
        answer = a + b;
        Debug.Log("Office Supplies total: " + answer);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
