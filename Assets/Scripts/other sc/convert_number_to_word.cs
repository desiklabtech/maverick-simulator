using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class convert_number_to_word : MonoBehaviour
{
    public int number;
    public string word;

    public List<string> ones = new List<string> {"Zero", "First", "Second", "Third", "Fourth", "Fifth", "Sixth", "Seventh", "Eighth", "Nineth" };
    public List<string> teens = new List<string> { "Tenth", "Eleventh", "Twelfth", "Thirteenth", "Fourteenth", "Fifteenth", "Sixteenth", "Seventeenth", "Eighteenth" , "Nineteenth" };
    public List<string> tens_ordinal = new List<string> { "", "", "Twentieth", "Thirtieth", "Fourtieth", "Fiftieth", "Sixtieth", "Seventieth", "Eightieth", "Ninetieth" };
    public List<string> tens = new List<string> { "", "", "Twenty", "Thirty", "Fourty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };
    // Start is called before the first frame update  
   
}
