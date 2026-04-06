using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class script_question_text : MonoBehaviour
{
    public Ref_Assessment_IMAGE script_assessment;
    public TextMeshProUGUI text_question;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GantiTextQuestion();
    }

    public void GantiTextQuestion()
    {
        text_question.text = "Question " + (script_assessment.Question_number + 1).ToString() + " of " + script_assessment.Question_.Length;
    }
}
