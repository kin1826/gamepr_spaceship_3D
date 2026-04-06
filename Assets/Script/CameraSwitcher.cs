using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    public Camera camFP;
    public Camera camTP;

    private Camera currentCam;

    void Start()
    {
        camFP.enabled = true;
        camTP.enabled = false;

        camFP.GetComponent<AudioListener>().enabled = false;
        camTP.GetComponent<AudioListener>().enabled = false;

        currentCam = camFP;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            SwitchCamera();
        }
    }

    void SwitchCamera()
    {
        if (currentCam == camFP)
        {
            camFP.enabled = false;
            camTP.enabled = true;

            camFP.GetComponent<AudioListener>().enabled = false;
            camTP.GetComponent<AudioListener>().enabled = true;
            
            currentCam = camTP;
        }
        else
        {
            camFP.enabled = true;
            camTP.enabled = false;

            camFP.GetComponent<AudioListener>().enabled = true;
            camTP.GetComponent<AudioListener>().enabled = false;

            currentCam = camFP;
        }
    }

    public Camera GetCurrentCamera()
    {
        return currentCam;
    }
}