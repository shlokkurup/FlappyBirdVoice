using UnityEngine;
using UnityEngine.Windows.Speech; // IMPORTANT: This API is Windows-only
using System.Linq;

/// <summary>
/// Handles voice commands to make the bird flap by calling the public FlapBird() 
/// method on the BirdScript.
///
/// NOTE: This script ONLY works when running the Unity Editor or build on Windows.
/// </summary>
public class VoiceFlapController : MonoBehaviour
{
    // The specific words the KeywordRecognizer will listen for
    private string[] keywords = new string[] { "Jump" };

    private KeywordRecognizer recognizer;
    private BirdScript birdController; 

    void Start()
    {
        // 1. Get the BirdController reference attached to the same GameObject
        birdController = GetComponent<BirdScript>(); 
        if (birdController == null)
        {
            Debug.LogError("BirdScript component not found on this object. Voice commands are disabled.");
            return;
        }

        // 2. Check for Windows Speech API support
        if (!PhraseRecognitionSystem.isSupported)
        {
            Debug.LogWarning("Windows Speech Recognition is not supported on this platform. Voice commands are disabled.");
            return;
        }

        // 3. Initialize the KeywordRecognizer and start listening
        recognizer = new KeywordRecognizer(keywords.ToArray());
        recognizer.OnPhraseRecognized += Recognizer_OnPhraseRecognized;
        recognizer.Start();
        Debug.Log($"Voice recognition started. Say one of these commands: {string.Join(", ", keywords)}");
    }

    private void Recognizer_OnPhraseRecognized(PhraseRecognizedEventArgs args)
    {
        Debug.Log($"Command Recognized: {args.text}!");
        
        // This calls the public FlapBird() function on your BirdScript
        birdController.FlapBird(); 
    }

    void OnApplicationQuit()
    {
        // Clean up resources when the application closes
        if (recognizer != null && recognizer.IsRunning)
        {
            recognizer.Stop();
            recognizer.Dispose();
        }
    }
}
