using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleUI : MonoBehaviour
{


    // Update is called once per frame
    void Update()
    {
        if (Input.anyKeyDown)
        {
            SceneManager.LoadScene("Scene_4_2D_Platformer");
        }

    }
}
