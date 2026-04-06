using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ITools
{
    void Activate();                 // saat mulai digunakan
    void Deactivate();               // saat berhenti digunakan
    void CheckInteraction();
    void ConnectComp();
    void DisconnectComp();
}
