using UnityEngine;

public class RaceHUD : MonoBehaviour
{
    VehicleController car;
    GUIStyle speedStyle, infoStyle, buttonStyle;
    float mobileGas, mobileSteer;
    bool mobileBrake;
    void Start() { car = FindFirstObjectByType<VehicleController>(); }
    void OnGUI()
    {
        if (speedStyle == null)
        {
            speedStyle = new GUIStyle(GUI.skin.label) { fontSize = 34, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
            infoStyle = new GUIStyle(GUI.skin.label) { fontSize = 15, normal = { textColor = Color.white } };
            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 20, fontStyle = FontStyle.Bold };
        }
        GUI.Box(new Rect(18, 18, 190, 86), "");
        GUI.Label(new Rect(32, 24, 165, 48), car ? Mathf.RoundToInt(car.SpeedKmh).ToString("000") + " km/h" : "000 km/h", speedStyle);
        GUI.Label(new Rect(32, 69, 165, 25), "ORVYN  /  CIRCUIT 01", infoStyle);
        if (Application.isMobilePlatform)
        {
            float y = Screen.height - 115;
            if (GUI.RepeatButton(new Rect(18, y, 85, 85), "◀", buttonStyle)) mobileSteer = -1; else if (GUI.RepeatButton(new Rect(112, y, 85, 85), "▶", buttonStyle)) mobileSteer = 1; else mobileSteer = 0;
            mobileGas = GUI.RepeatButton(new Rect(Screen.width - 205, y, 90, 85), "BRAKE", buttonStyle) ? -1 : (GUI.RepeatButton(new Rect(Screen.width - 105, y, 90, 85), "GAS", buttonStyle) ? 1 : 0);
            if (car) car.SetMobileInput(mobileGas, mobileSteer, mobileBrake);
        }
    }
}
