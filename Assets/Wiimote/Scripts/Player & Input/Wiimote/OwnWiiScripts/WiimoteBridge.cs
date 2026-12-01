
using UnityEngine;
using UnityEngine.InputSystem;
using WiimoteApi;

public class WiimoteBridge : MonoBehaviour
{
    private Wiimote remote;
    private WiimoteDevice device;
    private string lastExtensionStatus = "";

    void Start ()
    {
        WiimoteManager.FindWiimotes();

        if ( WiimoteManager.Wiimotes.Count == 0 )
        {
            Debug.LogError( "No Wiimote found!" );
            return;
        }

        remote = WiimoteManager.Wiimotes[ 0 ];

        device = InputSystem.AddDevice<WiimoteDevice>();

        remote.SendDataReportMode(
            InputDataType.REPORT_BUTTONS_ACCEL_EXT16
        );

        Debug.Log( "Wiimote Input System bridge ready!" );
    }

    void Update ()
    {
        if ( remote == null || device == null )
            return;

        int result;

        do
        {
            result = remote.ReadWiimoteData();
        }
        while ( result > 0 );

        string status = remote.current_ext.ToString();

        if ( status != lastExtensionStatus )
        {
            Debug.Log( "Extension status changed: " + status );
            lastExtensionStatus = status;
        }

        WiimoteState state = new WiimoteState();

        // A = Interact
        if ( remote.Button.a )
            state.buttons |= 1u;

        // B = Exit
        if ( remote.Button.b )
            state.buttons |= 2u;

        // Nunchuk movement
        if ( remote.Nunchuck != null )
        {
            float[ ] stick = remote.Nunchuck.GetStick01();

            float x = ( stick[ 0 ] - 0.5f ) * 2f;
            float y = ( stick[ 1 ] - 0.5f ) * 2f;

            if ( Mathf.Abs( x ) < 0.15f ) x = 0f;
            if ( Mathf.Abs( y ) < 0.15f ) y = 0f;

            state.nunchuckStick = new Vector2( x, y );
        }

        InputSystem.QueueStateEvent( device, state );
        if ( device.a.wasPressedThisFrame )
            Debug.Log( "WIIMOTE A - INTERACT" );

        if ( device.b.wasPressedThisFrame )
            Debug.Log( "WIIMOTE B - EXIT" );
    }
}
