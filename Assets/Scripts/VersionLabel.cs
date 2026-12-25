using TMPro;
using UnityEngine;

// Shows the installer's version (Player Settings > Version) on the text it sits on.
[RequireComponent(typeof(TMP_Text))]
public class VersionLabel : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<TMP_Text>().text = "v" + Application.version;
    }
}
